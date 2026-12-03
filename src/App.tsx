import { useEffect } from "react";
import { GameCanvas } from "./components/GameCanvas";
import { useSnakeGame } from "./hooks/useSnakeGame";
import type { Direction } from "./game/gameTypes";
import "./styles/game.css";

const keyDirections: Record<string, Direction> = {
  ArrowUp: "UP",
  w: "UP",
  ArrowDown: "DOWN",
  s: "DOWN",
  ArrowLeft: "LEFT",
  a: "LEFT",
  ArrowRight: "RIGHT",
  d: "RIGHT",
};

export default function App() {
  const {
    game,
    start,
    pause,
    toggle,
    restart,
    changeDirection,
  } = useSnakeGame();

  useEffect(() => {
    function handleKeyDown(event: KeyboardEvent) {
      // Lower-case letters so W/A/S/D also work with Caps Lock or Shift.
      const direction =
        keyDirections[event.key.length === 1 ? event.key.toLowerCase() : event.key];

      if (direction) {
        event.preventDefault();
        changeDirection(direction);
      }

      if (event.code === "Space" && !event.repeat) {
        event.preventDefault();
        toggle();
      }
    }

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [changeDirection, toggle]);

  return (
    <main className="game-page">
      <section className="game-panel">
        <header className="game-header">
          <h1>Snake</h1>
        </header>

        <div className="lcd-screen">
          <div className="lcd-status">
            <span>SNAKE II</span>
            <span>SCORE {game.score}</span>
          </div>

          <GameCanvas game={game} />
        </div>

        <div className="direction-controls" aria-label="Movement controls">
          <div className="direction-controls__row">
            <button onClick={() => changeDirection("UP")}>Up</button>
            <button onClick={() => changeDirection("LEFT")}>Left</button>
            <button onClick={() => changeDirection("DOWN")}>Down</button>
            <button onClick={() => changeDirection("RIGHT")}>Right</button>
          </div>
        </div>

        <div className="actions">
          {game.status === "IDLE" && (
            <button onClick={start}>Start</button>
          )}

          {game.status === "RUNNING" && (
            <button onClick={pause}>Pause</button>
          )}

          {game.status === "PAUSED" && (
            <button onClick={pause}>Resume</button>
          )}

          <button onClick={restart}>Restart</button>
        </div>

        {game.status === "GAME_OVER" && (
          <div role="dialog" aria-labelledby="game-over-heading" className="game-score">
            <h2 id="game-over-heading">Game over</h2>
            <p>Your score was {game.score}.</p>
            <button onClick={restart}>Play again</button>
          </div>
        )}
      </section>
    </main>
  );
}