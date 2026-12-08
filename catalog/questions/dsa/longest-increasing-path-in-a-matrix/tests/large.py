"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_grid(rng):
    # Small values, so ties between neighbours are common.
    return {"matrix": [[rng.int(0, 9) for _ in range(5)] for _ in range(4)]}


def wide_grid(rng):
    return {"matrix": [[rng.int(0, 30) for _ in range(6)] for _ in range(6)]}


def random_grid(rng):
    # 200 by 200 with values across the whole allowed range: increasing runs stay short.
    return {"matrix": [[rng.int(0, 2147483647) for _ in range(200)] for _ in range(200)]}


def snake_grid(rng):
    # Values rise along a snake that visits every cell, so the longest path covers all 40,000 cells.
    # Stepping along the snake is one step to a neighbour each time, and the last cell holds 2^31 - 1, the largest allowed value.
    n = 200
    matrix = []
    for i in range(n):
        row = []
        for j in range(n):
            pos = i * n + (j if i % 2 == 0 else n - 1 - j)
            row.append(pos * 53687 if pos < n * n - 1 else 2147483647)
        matrix.append(row)
    return {"matrix": matrix}


def flat_grid(rng):
    # Every cell holds the same value, so no step goes up and every path has one cell.
    v = rng.int(0, 1000)
    return {"matrix": [[v] * 200 for _ in range(200)]}


def ramp_grid(rng):
    # Values climb with every step right or down, so every monotone route counts: the paths are too many
    # to count and a search with no memo never finishes.
    return {"matrix": [[(i + j) * 4 + rng.int(0, 3) for j in range(200)] for i in range(200)]}
