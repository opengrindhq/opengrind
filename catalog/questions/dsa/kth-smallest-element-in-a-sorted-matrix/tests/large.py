"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300
LOW = -1_000_000_000


def random_grid(rng):
    # Each cell is at least the cell above it and the cell to its left, so rows and columns are sorted.
    m = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(N):
            up = m[i - 1][j] if i else LOW
            left = m[i][j - 1] if j else LOW
            m[i][j] = max(up, left) + rng.int(0, 3_000_000)
    return {"matrix": m, "k": rng.int(1, N * N)}


def ramp_grid(rng):
    # Every cell is larger than the one before it in reading order, from -10^9 up to about 10^9.
    m = [[LOW + (i * N + j) * 22_222 for j in range(N)] for i in range(N)]
    return {"matrix": m, "k": rng.int(1, N * N)}


def plateau_grid(rng):
    # Six values, each filling a band of diagonals, so most values repeat many times.
    m = [[(i + j) // 100 for j in range(N)] for i in range(N)]
    return {"matrix": m, "k": rng.int(N * N // 3, N * N * 2 // 3)}
