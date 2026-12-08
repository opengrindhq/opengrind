# Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
# the arguments by name. Expected outputs are computed by the build, never written here.

N = 100


def random_grid(rng):
    # Random values, then pushed up so every row and every column is sorted.
    grid = []
    for i in range(N):
        row = []
        for j in range(N):
            v = rng.int(1, 100_000)
            if i > 0 and grid[i - 1][j] > v:
                v = grid[i - 1][j]
            if j > 0 and row[j - 1] > v:
                v = row[j - 1]
            row.append(v)
        grid.append(row)
    return {'mat': grid}


def full_grid(rng):
    # Every value at the limit: the largest possible answer.
    return {'mat': [[100_000] * N for _ in range(N)]}


def rising_grid(rng):
    # Values climb along each row and each column, all distinct, up to 99991.
    return {'mat': [[(i * N + j) * 10 + 1 for j in range(N)] for i in range(N)]}
