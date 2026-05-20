import { useEffect, useState } from "react";
import { Link } from "react-router-dom";

const DESCRIPTION_WORD_LIMIT = 34;
const FALLBACK_HERO_COLOR = "rgb(48, 38, 38)";

function limitWords(text, wordLimit = DESCRIPTION_WORD_LIMIT) {
  if (!text) {
    return "Details are being updated.";
  }

  const words = text.trim().split(/\s+/).filter(Boolean);

  if (words.length <= wordLimit) {
    return text;
  }

  return `${words.slice(0, wordLimit).join(" ")}...`;
}

function getAverageColor(imageUrl) {
  return new Promise((resolve) => {
    if (!imageUrl) {
      resolve(FALLBACK_HERO_COLOR);
      return;
    }

    const image = new Image();
    image.crossOrigin = "anonymous";

    image.onload = () => {
      try {
        const canvas = document.createElement("canvas");
        const context = canvas.getContext("2d", { willReadFrequently: true });

        if (!context) {
          resolve(FALLBACK_HERO_COLOR);
          return;
        }

        canvas.width = 24;
        canvas.height = 36;
        context.drawImage(image, 0, 0, canvas.width, canvas.height);

        const pixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
        let red = 0;
        let green = 0;
        let blue = 0;
        let samples = 0;

        for (let index = 0; index < pixels.length; index += 4) {
          if (pixels[index + 3] < 180) {
            continue;
          }

          red += pixels[index];
          green += pixels[index + 1];
          blue += pixels[index + 2];
          samples += 1;
        }

        if (!samples) {
          resolve(FALLBACK_HERO_COLOR);
          return;
        }

        resolve(`rgb(${Math.round(red / samples)}, ${Math.round(green / samples)}, ${Math.round(blue / samples)})`);
      } catch {
        resolve(FALLBACK_HERO_COLOR);
      }
    };

    image.onerror = () => resolve(FALLBACK_HERO_COLOR);
    image.src = imageUrl;
  });
}

export function HeroCarousel({ items }) {
  const [activeIndex, setActiveIndex] = useState(0);
  const [activeColor, setActiveColor] = useState(FALLBACK_HERO_COLOR);

  useEffect(() => {
    if (!items?.length) {
      return undefined;
    }

    const timer = window.setInterval(() => {
      setActiveIndex((currentIndex) => (currentIndex + 1) % items.length);
    }, 5000);

    return () => window.clearInterval(timer);
  }, [items]);

  useEffect(() => {
    if (!items?.length) {
      return undefined;
    }

    let isMounted = true;
    const activeItem = items[activeIndex];

    getAverageColor(activeItem?.coverUrl || activeItem?.bannerUrl).then((color) => {
      if (isMounted) {
        setActiveColor(color);
      }
    });

    return () => {
      isMounted = false;
    };
  }, [activeIndex, items]);

  if (!items?.length) {
    return null;
  }

  const goToPrevious = () => {
    setActiveIndex((currentIndex) => (currentIndex - 1 + items.length) % items.length);
  };

  const goToNext = () => {
    setActiveIndex((currentIndex) => (currentIndex + 1) % items.length);
  };

  const getSlidePosition = (index) => {
    if (index === activeIndex) {
      return "is-active";
    }

    if (index === (activeIndex - 1 + items.length) % items.length) {
      return "is-previous";
    }

    if (index === (activeIndex + 1) % items.length) {
      return "is-next";
    }

    return "is-hidden";
  };

  return (
    <section className="hero" style={{ "--hero-accent": activeColor }}>
      <div className="hero__viewport">
        <button className="hero__arrow hero__arrow--previous" onClick={goToPrevious} type="button" aria-label="Previous manga">
          {"<"}
        </button>

        <div className="hero__track">
          {items.map((item, index) => (
            <article className={`hero-card ${getSlidePosition(index)}`} key={item.id} aria-hidden={index !== activeIndex}>
              <img className="hero-card__backdrop" src={item.bannerUrl || item.coverUrl} alt="" />
              <div className="hero-card__shade" />
              <div className="hero-card__body">
                <div className="hero-card__copy">
                  <p className="eyebrow">Hot manga</p>
                  <h1>{item.title}</h1>
                  <p className="hero-card__description">{limitWords(item.description)}</p>
                  <div className="hero__meta">
                    <span>{item.ratingLabel}</span>
                    <span>{item.status}</span>
                    <span>Latest chapter: {item.latestChapter}</span>
                  </div>
                </div>

                <div className="hero-card__cover-panel">
                  <img className="hero-card__cover" src={item.coverUrl} alt={`${item.title} cover`} />
                  <Link className="hero-card__button" to={`/manga/${item.id}`} tabIndex={index === activeIndex ? 0 : -1}>
                    View details
                  </Link>
                </div>
              </div>
            </article>
          ))}
        </div>

        <button className="hero__arrow hero__arrow--next" onClick={goToNext} type="button" aria-label="Next manga">
          {">"}
        </button>
      </div>

      <div className="hero__dots">
        {items.map((item, index) => (
          <button
            key={item.id}
            className={index === activeIndex ? "is-active" : ""}
            onClick={() => setActiveIndex(index)}
            type="button"
            aria-label={`Go to ${item.title}`}
          />
        ))}
      </div>
    </section>
  );
}
