"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_penguins(rng):
    def side():
        out = []
        for _ in range(N):
            h = rng.int(1, 10_000)
            out.append(h if rng.int(0, 1) == 1 else -h)
        return out
    return {"males": side(), "females": side()}


def all_pairable(rng):
    return {"males": [1] * N, "females": [-10_000] * N}


def rising_max(rng):
    return {"males": [-(i * 10_000 // N + 1) for i in range(N)], "females": [i * 10_000 // N + 1 for i in range(N)]}
