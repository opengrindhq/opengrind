"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def distinct_shuffled(rng):
    # Every value different, then shuffled. Step 7919 shares no factor with 10^9, so the values never repeat.
    values = [1 + (i * 7919) % 1_000_000_000 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values}


def runs_of_three(rng):
    # Runs of three equal values. Each run uses its own value, so no two runs meet.
    return {"nums": [1_000_000_000 - i // 3 for i in range(N)]}


def small_range(rng):
    # Five values scattered over the whole array, so their spans overlap.
    return {"nums": [rng.int(1, 5) for _ in range(N)]}
