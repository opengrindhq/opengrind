"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_repeat(rng):
    # The numbers 1 to n, plus one extra copy of a random value, shuffled.
    nums = list(range(1, N + 1)) + [rng.int(1, N)]
    rng.shuffle(nums)
    return {"nums": nums}


def repeat_at_top(rng):
    # The largest allowed value is the one that repeats.
    nums = list(range(1, N + 1)) + [N]
    rng.shuffle(nums)
    return {"nums": nums}


def repeat_three_times(rng):
    # One value appears three times and one value is missing, so the sum of the list gives no answer.
    d = rng.int(1, N - 1)
    nums = [v for v in range(1, N + 1) if v != N] + [d, d]
    rng.shuffle(nums)
    return {"nums": nums}
