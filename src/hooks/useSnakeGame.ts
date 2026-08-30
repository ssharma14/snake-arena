import { useCallback, useEffect, useRef, useState } from "react";
import { INITIAL_SPEED } from "../game/constants";
import {
  advanceGame,
  canChangeDirection,
  createInitialState,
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

  const pause = useCallback(() => {
    setGame((current) => ({
      ...current,
      status:
        current.status === "PAUSED" ? "RUNNING" : "PAUSED",
    }));
  }, []);

  const restart = useCallback(() => {
    setGame({
      ...createInitialState(),
      status: "RUNNING",
    });
  }, []);

  const changeDirection = useCallback((direction: Direction) => {
    setGame((current) => {
      if (!canChangeDirection(current.nextDirection, direction)) {
        return current;
      }

      return {
        ...current,
        nextDirection: direction,
      };
    });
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
    restart,
    changeDirection,
  };
}