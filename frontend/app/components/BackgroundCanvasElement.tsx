"use client";

import { useEffect, useRef, useState } from "react";

export default function BackgroundCanvasElement() {
  const [size, setSize] = useState({ x: 0, y: 0 });
  const canvasElement = useRef<HTMLCanvasElement>(null);
  const canvasRenderingContext = useRef<CanvasRenderingContext2D>(null);

  const maximumTravelOffset = 100;
  const minimumTimeOffset = 500;

  useEffect(() => {
    function changeCanvasSize() {
      setSize({
        x: window.innerWidth,
        y: window.innerHeight,
      });
    }

    /**
     * The renderer that draws the effect.
     * @param callback
     */
    function drawCanvas(callback: number) {
      canvasRenderingContext.current!.clearRect(
        0,
        0,
        canvasElement.current!.width,
        canvasElement.current!.height,
      );

      const xyOffset = (callback / minimumTimeOffset) % maximumTravelOffset;
      for (
        let x = xyOffset;
        x < canvasElement.current!.width;
        x += maximumTravelOffset
      ) {
        for (
          let y = xyOffset;
          y < canvasElement.current!.height;
          y += maximumTravelOffset
        ) {
          canvasRenderingContext.current!.fillStyle = "white";
          canvasRenderingContext.current!.fillRect(x, y, 1, 1);
        }
      }

      requestAnimationFrame(drawCanvas);
    }

    if (canvasElement.current != null) {
      canvasRenderingContext.current = canvasElement.current.getContext("2d");

      if (canvasRenderingContext.current == null) return;

      requestAnimationFrame(drawCanvas);
      changeCanvasSize();
      // Add an event listener for the specified scale changes.
      window.addEventListener("resize", changeCanvasSize);

      return () => {
        window.removeEventListener("resize", changeCanvasSize);
      };
    }
  }, []);

  return (
    <canvas
      ref={canvasElement}
      className="left-0 top-0 fixed bg-black -z-10"
      width={size.x}
      height={size.y}
    >
      Your browser doesn&apos;t support HTML canvas!
    </canvas>
  );
}
