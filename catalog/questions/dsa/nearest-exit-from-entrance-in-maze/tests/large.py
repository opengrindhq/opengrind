"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def open_grid(rng):
    # Every cell is empty, so the answer is the distance from the entrance to the nearest edge.
    row, col = rng.int(40, 60), rng.int(40, 60)
    return {"maze": [["."] * 100 for _ in range(100)], "entrance": [row, col]}


def random_walls(rng):
    # About a third of the cells are walls. The entrance is forced to be empty.
    maze = [["+" if rng.int(1, 100) <= 35 else "." for _ in range(100)] for _ in range(100)]
    row, col = rng.int(0, 99), rng.int(0, 99)
    maze[row][col] = "."
    return {"maze": maze, "entrance": [row, col]}


def snake(rng):
    # A single corridor that winds down the grid, with one gap in each wall row. The only exit is at the far end.
    maze = [["+"] * 100 for _ in range(100)]
    for row in range(1, 98, 2):
        for col in range(1, 99):
            maze[row][col] = "."
    for row in range(2, 97, 2):
        maze[row][98 if (row // 2) % 2 == 1 else 1] = "."
    maze[98][1] = "."
    maze[99][1] = "."
    return {"maze": maze, "entrance": [1, 1]}
