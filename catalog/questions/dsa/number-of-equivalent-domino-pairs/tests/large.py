"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 40_000


def random_dominoes(rng):
    return {"dominoes": [[rng.int(1, 9), rng.int(1, 9)] for _ in range(N)]}


def same_domino(rng):
    # Every domino is the same one at the top of the range: the largest possible answer.
    return {"dominoes": [[9, 9] for _ in range(N)]}


def mirrored_mix(rng):
    # Random dominoes, every other one turned round, so most of them match something.
    dominoes = []
    for i in range(N):
        a, b = rng.int(1, 9), rng.int(1, 9)
        dominoes.append([a, b] if i % 2 else [b, a])
    return {"dominoes": dominoes}
