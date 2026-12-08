# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    x = rng.int(-100, 100)
    y = rng.int(-100, 100)
    i = rng.int(0, N - 2)
    j = rng.int(i + 1, N - 1)
    total = values[i] * x + values[j] * y
    return {"values": values, "x": x, "y": y, "total": total}


def full_row(rng):
    # Every value at the limit, so every pair matches: the largest possible answer.
    return {"values": [10_000] * N, "x": 1, "y": 1, "total": 20_000}


def dense_row(rng):
    # Small values and small coefficients, so many pairs hit the same total.
    values = [rng.int(-5, 5) for _ in range(N)]
    return {"values": values, "x": 2, "y": 3, "total": rng.int(-20, 20)}
