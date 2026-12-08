"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_spread(rng):
    # Distinct positions spread over the whole range, in a random order, with random directions and time.
    base = list(range(N))
    rng.shuffle(base)
    nums = [x * 20_000 - 1_000_000_000 for x in base]
    s = "".join("R" if rng.int(0, 1) == 1 else "L" for _ in range(N))
    return {"nums": nums, "s": s, "d": rng.int(0, 1_000_000_000)}


def all_right(rng):
    # Evenly spaced positions that all walk right for the longest allowed time.
    return {"nums": [-2_000_000_000 + 40_000 * i for i in range(N)], "s": "R" * N, "d": 1_000_000_000}


def alternating(rng):
    # The same spread, with directions alternating between right and left.
    return {"nums": [-2_000_000_000 + 40_000 * i for i in range(N)], "s": "RL" * (N // 2), "d": 1_000_000_000}
