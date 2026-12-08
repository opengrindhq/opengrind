"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_row(rng):
    # 5000 distinct values spread over the whole range; the answer is small.
    seen = set()
    while len(seen) < 5000:
        seen.add(rng.int(1, 1_000_000_000))
    values = sorted(seen)
    rng.shuffle(values)
    return {"arr": values}


def block_row(rng):
    # 100 blocks of 50 consecutive values, each block shuffled and far from the others.
    arr = []
    for b in range(100):
        base = 1 + b * 10_000_000
        block = list(range(base, base + 50))
        rng.shuffle(block)
        arr.extend(block)
    return {"arr": arr}


def top_run(rng):
    # 5000 consecutive values ending at the limit, in shuffled order: the whole row is one run.
    values = list(range(1_000_000_000 - 4999, 1_000_000_001))
    rng.shuffle(values)
    return {"arr": values}
