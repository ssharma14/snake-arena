import { useCallback, useEffect, useRef, useState } from "react";
import { INITIAL_SPEED } from "../game/constants";
import {
  advanceGame,
  createInitialState,
  requestDirection,
  toggleRunning,
} from "../game/gameEngine";
import type { Direction } from "../game/gameTypes";

export function useSnakeGame() {
  const [game, setGame] = useState(createInitialState);
  const timerRef = useRef<number | null>(null);

  const start = useCallback(() => {
    setGame((current) => ({
      ...(current.status === "GAME_OVER"
        ? createInitialState()
        : current),
      status: "RUNNING",
    }));
  }, []);

  // Pause / resume only; does nothing before the game starts or after it ends.
  const pause = useCallback(() => {
    setGame((current) =>
      current.status === "RUNNING" || current.status === "PAUSED"
        ? toggleRunning(current)
        : current,
    );
  }, []);

  // Space bar: start, pause/resume, or play again.
  const toggle = useCallback(() => {
    setGame(toggleRunning);
  }, []);

  const restart = useCallback(() => {
    setGame({
      ...createInitialState(),
      status: "RUNNING",
    });
  }, []);

  const changeDirection = useCallback((direction: Direction) => {
    setGame((current) => requestDirection(current, direction));
  }, []);

  useEffect(() => {
    if (game.status !== "RUNNING") {
      return;
    }

    timerRef.current = window.setInterval(() => {
      setGame((current) => advanceGame(current));
    }, INITIAL_SPEED);

    return () => {
      if (timerRef.current !== null) {
        window.clearInterval(timerRef.current);
      }
    };
  }, [game.status]);

  return {
    game,
    start,
    pause,
    toggle,
    restart,
    changeDirection,
  };
}