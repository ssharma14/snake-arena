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

function generateFood(snake: Position[]): Position {
  const availableCells: Position[] = [];

  for (let y = 0; y < GRID_SIZE; y += 1) {
    for (let x = 0; x < GRID_SIZE; x += 1) {
      const position = { x, y };

      if (!snake.some((segment) => positionsMatch(segment, position))) {
        availableCells.push(position);
      }
    }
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

  return {
    ...state,
    snake: nextSnake,
    food: ateFood ? generateFood(nextSnake) : state.food,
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