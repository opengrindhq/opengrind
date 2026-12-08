"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_top(rng):
    # Every tree gives the highest kind the limits allow, so one basket holds the whole row.
    return {"fruits": [N - 1] * N}


def few_kinds(rng):
    # Five kinds in random order.
    return {"fruits": [rng.int(0, 4) for _ in range(N)]}


def blocks(rng):
    # Blocks of 700 trees of one kind, with the kinds 0, 1, 2 in turn. The best run covers two neighbouring blocks.
    return {"fruits": [(i // 700) % 3 for i in range(N)]}
