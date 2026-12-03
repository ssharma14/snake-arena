import { describe, expect, it } from "vitest";
import {
  advanceGame,
  createInitialState,
  generateFood,
  requestDirection,
  toggleRunning,
} from "./gameEngine";
import { GRID_SIZE } from "./constants";
import type { GameState, Position } from "./gameTypes";

const running = (overrides: Partial<GameState> = {}): GameState => ({
  ...createInitialState(),
  status: "RUNNING",
  ...overrides,
});

describe("advanceGame", () => {
  it("moves the snake one cell in its direction", () => {
    const next = advanceGame(running());
    expect(next.snake[0]).toEqual({ x: 11, y: 10 });
    expect(next.snake).toHaveLength(3);
  });

  it("grows and scores when eating food", () => {
    const next = advanceGame(running({ food: { x: 11, y: 10 } }));
    expect(next.snake).toHaveLength(4);
    expect(next.score).toBe(10);
    expect(next.snake).not.toContainEqual(next.food);
  });

  it("ends the game when hitting a wall", () => {
    const state = running({ snake: [{ x: GRID_SIZE - 1, y: 0 }] });
    expect(advanceGame(state).status).toBe("GAME_OVER");
  });

  it("does nothing unless running", () => {
    const paused = running({ status: "PAUSED" });
    expect(advanceGame(paused)).toBe(paused);
  });
});

describe("requestDirection", () => {
  it("never lets two quick turns reverse the snake into itself", () => {
    // Moving RIGHT; press UP then LEFT before the next tick.
    let state = running();
    state = requestDirection(state, "UP");
    state = requestDirection(state, "LEFT");
    expect(state.nextDirection).toBe("UP");
    expect(advanceGame(state).status).toBe("RUNNING");
  });

  it("ignores a direct reversal", () => {
    expect(requestDirection(running(), "LEFT").nextDirection).toBe("RIGHT");
  });
});

describe("toggleRunning (space bar)", () => {
  it("starts, pauses and resumes", () => {
    const started = toggleRunning(createInitialState());
    expect(started.status).toBe("RUNNING");
    expect(toggleRunning(started).status).toBe("PAUSED");
    expect(toggleRunning(toggleRunning(started)).status).toBe("RUNNING");
  });

  it("starts a fresh game after a game over (instead of un-pausing a dead snake)", () => {
    const over = running({ status: "GAME_OVER", score: 50 });
    const next = toggleRunning(over);
    expect(next.status).toBe("RUNNING");
    expect(next.score).toBe(0);
  });
});

describe("generateFood", () => {
  it("returns null when the board is full", () => {
    const everyCell: Position[] = [];
    for (let y = 0; y < GRID_SIZE; y += 1) {
      for (let x = 0; x < GRID_SIZE; x += 1) everyCell.push({ x, y });
    }
    expect(generateFood(everyCell)).toBeNull();
  });
});
