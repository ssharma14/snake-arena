import { GRID_SIZE } from "./constants";
import type {
  Direction,
  GameState,
  Position,
} from "./gameTypes";

export function createInitialState(): GameState {
  return {
    snake: [
      { x: 10, y: 10 },
      { x: 9, y: 10 },
      { x: 8, y: 10 },
    ],
    food: { x: 14, y: 10 },
    direction: "RIGHT",
    nextDirection: "RIGHT",
    score: 0,
    status: "IDLE",
  };
}

function getNextHead(
  head: Position,
  direction: Direction,
): Position {
  const movement: Record<Direction, Position> = {
    UP: { x: 0, y: -1 },
    DOWN: { x: 0, y: 1 },
    LEFT: { x: -1, y: 0 },
    RIGHT: { x: 1, y: 0 },
  };

  return {
    x: head.x + movement[direction].x,
    y: head.y + movement[direction].y,
  };
}

function positionsMatch(a: Position, b: Position): boolean {
  return a.x === b.x && a.y === b.y;
}

function hitWall(head: Position): boolean {
  return (
    head.x < 0 ||
    head.x >= GRID_SIZE ||
    head.y < 0 ||
    head.y >= GRID_SIZE
  );
}

function hitSnake(head: Position, snake: Position[]): boolean {
  return snake.some((segment) => positionsMatch(head, segment));
}

// Returns null when the snake fills the whole board (no free cell left).
export function generateFood(snake: Position[]): Position | null {
  const availableCells: Position[] = [];

  for (let y = 0; y < GRID_SIZE; y += 1) {
    for (let x = 0; x < GRID_SIZE; x += 1) {
      const position = { x, y };

      if (!snake.some((segment) => positionsMatch(segment, position))) {
        availableCells.push(position);
      }
    }
  }

  if (availableCells.length === 0) {
    return null;
  }

  return availableCells[
    Math.floor(Math.random() * availableCells.length)
  ];
}

export function advanceGame(state: GameState): GameState {
  if (state.status !== "RUNNING") {
    return state;
  }

  const head = state.snake[0];
  const nextHead = getNextHead(head, state.nextDirection);
  const ateFood = positionsMatch(nextHead, state.food);

  const collisionBody = ateFood
    ? state.snake
    : state.snake.slice(0, -1);

  if (hitWall(nextHead) || hitSnake(nextHead, collisionBody)) {
    return {
      ...state,
      status: "GAME_OVER",
    };
  }

  const nextSnake = [nextHead, ...state.snake];

  if (!ateFood) {
    nextSnake.pop();
  }

  const nextFood = ateFood ? generateFood(nextSnake) : state.food;

  return {
    ...state,
    snake: nextSnake,
    // The board is full: nowhere left to put food, so the game ends.
    food: nextFood ?? state.food,
    status: nextFood ? state.status : "GAME_OVER",
    direction: state.nextDirection,
    score: ateFood ? state.score + 10 : state.score,
  };
}

export function canChangeDirection(
  current: Direction,
  requested: Direction,
): boolean {
  const opposites: Record<Direction, Direction> = {
    UP: "DOWN",
    DOWN: "UP",
    LEFT: "RIGHT",
    RIGHT: "LEFT",
  };

  return opposites[current] !== requested;
}

// Applies a direction key press. Turns are checked against the direction the
// snake actually moved last tick, not the one already queued: otherwise two
// quick presses (e.g. UP then LEFT while moving RIGHT) within one tick would
// turn the snake straight back into its own neck.
export function requestDirection(
  state: GameState,
  requested: Direction,
): GameState {
  if (
    state.status === "GAME_OVER" ||
    !canChangeDirection(state.direction, requested)
  ) {
    return state;
  }

  return { ...state, nextDirection: requested };
}

// Space bar: start, pause/resume, or play again after a game over.
export function toggleRunning(state: GameState): GameState {
  switch (state.status) {
    case "IDLE":
    case "PAUSED":
      return { ...state, status: "RUNNING" };
    case "RUNNING":
      return { ...state, status: "PAUSED" };
    case "GAME_OVER":
      return { ...createInitialState(), status: "RUNNING" };
  }
}