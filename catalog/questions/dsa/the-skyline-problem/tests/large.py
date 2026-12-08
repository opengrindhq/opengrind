"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def large_random(rng):
    lefts = sorted(rng.int(0, 1_000_000_000) for _ in range(N))
    buildings = []
    for left in lefts:
        right = left + rng.int(1, 1_000_000)
        height = rng.int(1, 2_147_483_647)
        buildings.append([left, right, height])
    return {"buildings": buildings}


def large_all_equal(rng):
    # Every block is 7 tall and overlaps its neighbours, so the outline never changes height inside the run.
    return {"buildings": [[i, i + 2, 7] for i in range(N)]}


def large_steps(rng):
    # Each block starts 10 after the last and is one taller, so the outline rises at almost every block.
    return {"buildings": [[i * 10, i * 10 + 15, i + 1] for i in range(N)]}
