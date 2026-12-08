"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_small_range(rng):
    nums = [rng.int(1, 3) for _ in range(N)]
    length = rng.int(1, 4)
    pattern = [rng.int(-1, 1) for _ in range(length)]
    return {"nums": nums, "pattern": pattern}


def flat_run(rng):
    # One long flat run and a pattern of flat steps as long as half the array.
    return {"nums": [5] * N, "pattern": [0] * (N // 2)}


def zigzag_pattern(rng):
    # The steps alternate up and down, and so does the pattern, so almost every start nearly matches.
    nums = [1 if i % 2 == 0 else 2 for i in range(N)]
    pattern = [1 if i % 2 == 0 else -1 for i in range(N // 2)]
    return {"nums": nums, "pattern": pattern}
