"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def rising(rng):
    # Every step is 200,000 higher than the last, from -10^9 up to just under 10^9.
    return {"nums": [-10**9 + i * 200_000 for i in range(N)]}


def random_values(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def long_runs(rng):
    # Rises of 1 to 60 values, each step up by up to 1,000, then a fresh start somewhere else.
    nums = []
    value = rng.int(-10**9, 10**9 - 100_000)
    while len(nums) < N:
        for _ in range(rng.int(1, 60)):
            if len(nums) == N:
                break
            nums.append(value)
            value += rng.int(1, 1000)
        value = rng.int(-10**9, 10**9 - 100_000)
    return {"nums": nums}
