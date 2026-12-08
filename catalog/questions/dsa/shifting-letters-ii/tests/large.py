"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def piled_shifts(rng):
    return {"s": "a", "shifts": [[0, 0, 1] for _ in range(52)]}


def random_long(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    shifts = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        end = rng.int(start, N - 1)
        shifts.append([start, end, rng.int(0, 1)])
    return {"s": s, "shifts": shifts}


def full_ranges(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s": s, "shifts": [[0, N - 1, rng.int(0, 1)] for _ in range(N)]}


def short_ranges(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    shifts = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        end = min(N - 1, start + rng.int(0, 5))
        shifts.append([start, end, rng.int(0, 1)])
    return {"s": s, "shifts": shifts}
