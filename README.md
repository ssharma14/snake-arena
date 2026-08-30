# Snake Arena

A classic Snake game built with React, TypeScript, and Vite. Rendered on an HTML canvas with a retro "SNAKE II" look.

## Play

- **Move:** Arrow keys or `W` `A` `S` `D` (on-screen buttons also work)
- **Start / Pause / Resume:** `Space`
- Eat food to grow and score **+10** per bite
- Hitting a wall or your own tail ends the game

## Getting started

```bash
pnpm install
pnpm dev       # start dev server with HMR
```

Other scripts:

```bash
pnpm build     # type-check and build for production
pnpm preview   # preview the production build
pnpm lint      # run ESLint
pnpm test      # run Vitest
```

## Project structure

```
src/
├── game/
│   ├── constants.ts    # grid size, cell size, tick speed
│   ├── gameEngine.ts   # pure game logic: movement, collisions, food
│   └── gameTypes.ts    # shared types
├── hooks/
│   └── useSnakeGame.ts # game loop + state management
├── components/
│   └── GameCanvas.tsx  # canvas renderer
├── styles/
│   └── game.css
└── App.tsx             # keyboard input and layout
```

## Configuration

Tweak the game in `src/game/constants.ts`:

| Constant        | Default | Description                     |
| --------------- | ------- | ------------------------------- |
| `GRID_SIZE`     | `20`    | Board is `GRID_SIZE × GRID_SIZE` cells |
| `CELL_SIZE`     | `16`    | Pixel size of each cell         |
| `INITIAL_SPEED` | `140`   | Milliseconds per tick           |

## Tech stack

- [React 19](https://react.dev)
- [TypeScript](https://www.typescriptlang.org)
- [Vite](https://vite.dev)
- [Vitest](https://vitest.dev)
