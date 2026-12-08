"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def near_copies(rng):
    # Base numbers, each followed by variants made with one digit swap, so many pairs are close.
    values = []
    while len(values) < N:
        digits = list(str(rng.int(1, 999_999)))
        values.append(int("".join(digits)))
        for _ in range(3):
            if len(values) >= N:
                break
            i = rng.int(0, len(digits) - 1)
            j = rng.int(0, len(digits) - 1)
            swapped = list(digits)
            swapped[i], swapped[j] = swapped[j], swapped[i]
            values.append(int("".join(swapped)))
    rng.shuffle(values)
    return {"nums": values}


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def all_max_values(rng):
    return {"nums": [1_000_000] * N}
