"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 9999


def large_no_fixed(rng):
    # Every value is odd and ahead of its position, so no position matches.
    return {"arr": [2 * i + 1 for i in range(N)]}


def large_fixed_at(rng):
    # Positions before k hold one less than their index; from k on, every value equals its index.
    # The first match is k, and every position from k on matches.
    k = rng.int(1, N - 1)
    return {"arr": [i - 1 for i in range(k)] + [i for i in range(k, N)]}


def large_random(rng):
    # Random distinct values across the whole range, sorted.
    return {"arr": sorted(set(rng.int(-10**9, 10**9) for _ in range(N)))}
