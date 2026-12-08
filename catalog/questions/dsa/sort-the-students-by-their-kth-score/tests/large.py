"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 250
N = 250


def random_table(rng):
    values = rng.sample(range(1, 100_001), M * N)
    score = [values[i * N:(i + 1) * N] for i in range(M)]
    return {"score": score, "k": rng.int(0, N - 1)}


def limit_table(rng):
    # 62,500 distinct values stepping from 1 up to 100,000, shuffled so both limits sit somewhere in the table.
    values = [1 + t * 99_999 // (M * N - 1) for t in range(M * N)]
    rng.shuffle(values)
    score = [values[i * N:(i + 1) * N] for i in range(M)]
    return {"score": score, "k": rng.int(0, N - 1)}


def ascending_table(rng):
    # Column 0 rises down the rows, so the sorted order is the reverse of the input.
    score = [[i * N + j + 1 for j in range(N)] for i in range(M)]
    return {"score": score, "k": 0}
