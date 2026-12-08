"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def rising_values(rng):
    return {"nums": [i + 1 for i in range(N)]}


def one_big_at_end(rng):
    # Every value is 1 except the last, which is at the limit and is never a jump start.
    return {"nums": [1] * (N - 1) + [100_000]}
