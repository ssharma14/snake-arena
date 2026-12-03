# Snake Arena

A classic Snake game built with React, TypeScript and Vite, drawn on an HTML canvas with a retro "SNAKE II" LCD look.

The game runs entirely in the browser: you don't need the backend to play.

## Play it

**Requirements:** [Node.js](https://nodejs.org) 20.19+ or 22.12+, and [pnpm](https://pnpm.io) (`npm install -g pnpm`, or `corepack enable`).

```bash
git clone https://github.com/ssharma14/snake-arena.git
cd snake-arena
pnpm install
pnpm dev
```

Then open http://localhost:5173.

### Controls

| Action | Keys |
| --- | --- |
| Move | Arrow keys or `W` `A` `S` `D` (the on-screen buttons work too) |
| Start / pause / resume | `Space` |
| Play again after a game over | `Space`, or the **Play again** button |
| Restart at any time | **Restart** button |

### Rules

- Eat the food to grow and score **+10** per bite.
- Hitting a wall or your own body ends the game.
- You can't reverse straight back into yourself; a turn in the opposite direction is ignored.
- If the snake fills the whole board there is no room left for food, and the game ends.

## Scripts

```bash
pnpm dev       # dev server with hot reload
pnpm test      # run the tests (Vitest)
pnpm lint      # ESLint
pnpm build     # type-check and build for production (output in dist/)
pnpm preview   # serve the production build locally
```

## Project structure

```
src/
├── game/
│   ├── constants.ts        # grid size, cell size, tick speed
│   ├── gameEngine.ts       # pure game logic: movement, turns, collisions, food, start/pause
│   ├── gameEngine.test.ts  # tests for the game logic
│   └── gameTypes.ts        # shared types
├── hooks/
│   └── useSnakeGame.ts     # game loop and state
├── components/
│   └── GameCanvas.tsx      # canvas renderer
├── styles/
│   └── game.css
└── App.tsx                 # keyboard input and layout
```

All game rules live in `gameEngine.ts` as plain functions that take a state and return a new one, so they can be tested without a browser.

## Configuration

Tweak the game in `src/game/constants.ts`:

| Constant        | Default | Description                     |
| --------------- | ------- | ------------------------------- |
| `GRID_SIZE`     | `20`    | Board is `GRID_SIZE × GRID_SIZE` cells |
| `CELL_SIZE`     | `16`    | Pixel size of each cell         |
| `INITIAL_SPEED` | `140`   | Milliseconds per tick           |

## Backend (work in progress)

`server/` holds an ASP.NET Core 10 API with EF Core and MySQL, split into `Domain`, `Application`, `Infrastructure` and `Api` projects, plus `Tests`. It currently has a players API; accounts, saved scores and a leaderboard are being built. The game doesn't use it yet.

To run it you need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and a MySQL server. Keep the connection string out of git with user-secrets:

```bash
cd server/SnakeArena.Api
dotnet user-secrets set "ConnectionStrings:SnakeArena" "server=localhost;database=snake_arena;user=...;password=..."
dotnet tool restore
dotnet ef database update --project ../SnakeArena.Infrastructure
dotnet run                     # http://localhost:5131
```

Run the backend tests from the repository root:

```bash
dotnet test server/SnakeArena.Tests
```

## Tech stack

- [React 19](https://react.dev)
- [TypeScript](https://www.typescriptlang.org)
- [Vite](https://vite.dev)
- [Vitest](https://vitest.dev)
- [ASP.NET Core](https://learn.microsoft.com/aspnet/core), [EF Core](https://learn.microsoft.com/ef/core) and MySQL (backend, in progress)
