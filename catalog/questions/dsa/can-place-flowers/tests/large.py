"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_row(rng):
    # Random flowers, never two side by side, as the statement guarantees.
    row = []
    for _ in range(N):
        prev_taken = bool(row) and row[-1] == 1
        row.append(1 if not prev_taken and rng.int(0, 2) == 0 else 0)
    return {"flowerbed": row, "n": rng.int(0, N // 2)}


def all_empty_fit(rng):
    # An empty row fits one flower in every other plot: (N + 1) // 2 of them.
    return {"flowerbed": [0] * N, "n": (N + 1) // 2}


def all_empty_over(rng):
    # One flower more than the row can hold.
    return {"flowerbed": [0] * N, "n": (N + 1) // 2 + 1}
