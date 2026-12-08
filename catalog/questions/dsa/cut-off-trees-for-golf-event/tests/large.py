"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_grid_few_trees(rng):
  m, n = 50, 50
  grid = [[1 for _ in range(n)] for _ in range(m)]
  height = 2
  for r in range(0, m, 10):
    for c in range(0, n, 10):
      grid[r][c] = height
      height += rng.int(5, 20)
  return {"forest": grid}


def large_grid_many_trees(rng):
  m, n = 40, 40
  grid = [[1 for _ in range(n)] for _ in range(m)]
  h = 2
  for r in range(m):
    for c in range(n):
      if (r + c) % 5 == 0 and (r, c) != (0, 0):
        grid[r][c] = h
        h += rng.int(1, 10)
      elif (r + c) % 11 == 3 and c != 0 and c != n - 1:
        grid[r][c] = 0
  return {"forest": grid}


def large_grid_unreachable(rng):
  m, n = 50, 50
  grid = [[1 for _ in range(n)] for _ in range(m)]
  for c in range(n):
    grid[40][c] = 0
  grid[45][45] = 999
  return {"forest": grid}
