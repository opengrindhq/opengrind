"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_plan(rng):
    # n = 300. A random permutation's inversion steps are built first, so every requirement is satisfiable.
    # Each position adds 0 or 1 inversions, and 150 random ends carry their true prefix count, plus the last end.
    steps = [rng.int(0, min(i, 1)) for i in range(300)]
    totals, running = [], 0
    for step in steps:
        running += step
        totals.append(running)
    ends = rng.sample(list(range(299)), 150) + [299]
    return {"n": 300, "requirements": [[e, totals[e]] for e in sorted(ends)]}


def dense_plan(rng):
    # n = 300 with a requirement at every end, each one true for a random step sequence.
    steps = [rng.int(0, min(i, 1)) for i in range(300)]
    totals, running = [], 0
    for step in steps:
        running += step
        totals.append(running)
    return {"n": 300, "requirements": [[e, totals[e]] for e in range(300)]}
