import { useEffect, useRef } from "react";
import {
  CANVAS_SIZE,
  CELL_SIZE,
  GRID_SIZE,
} from "../game/constants";
import type { GameState } from "../game/gameTypes";

type GameCanvasProps = {
  game: GameState;
};

const LCD_BACKGROUND = "#a7b579";
const LCD_PIXEL = "#202719";
const LCD_GRID = "rgba(32, 39, 25, 0.07)";

export function GameCanvas({ game }: GameCanvasProps) {
  const canvasRef = useRef<HTMLCanvasElement>(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    const context = canvas?.getContext("2d");

    if (!canvas || !context) {
      return;
    }

    context.imageSmoothingEnabled = false;

    // LCD screen background
    context.fillStyle = LCD_BACKGROUND;
    context.fillRect(0, 0, CANVAS_SIZE, CANVAS_SIZE);

    // Very subtle LCD pixel grid
    context.strokeStyle = LCD_GRID;
    context.lineWidth = 1;

    for (let index = 0; index <= GRID_SIZE; index += 1) {
      const position = index * CELL_SIZE;

      context.beginPath();
      context.moveTo(position, 0);
      context.lineTo(position, CANVAS_SIZE);
      context.stroke();

      context.beginPath();
      context.moveTo(0, position);
      context.lineTo(CANVAS_SIZE, position);
      context.stroke();
    }

    // Food
    context.fillStyle = LCD_PIXEL;
    context.fillRect(
      game.food.x * CELL_SIZE + 4,
      game.food.y * CELL_SIZE + 4,
      CELL_SIZE - 8,
      CELL_SIZE - 8,
    );

    // Snake body
    game.snake.forEach((segment) => {
      context.fillStyle = LCD_PIXEL;

      context.fillRect(
        segment.x * CELL_SIZE + 2,
        segment.y * CELL_SIZE + 2,
        CELL_SIZE - 4,
        CELL_SIZE - 4,
      );
    });
  }, [game]);

  return (
    <canvas
      ref={canvasRef}
      width={CANVAS_SIZE}
      height={CANVAS_SIZE}
      aria-label={`Snake game board. Score: ${game.score}`}
    />
  );
}