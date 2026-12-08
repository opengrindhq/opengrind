"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def large_random(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def large_near_top(rng):
    return {"nums": [rng.int(90, 100) for _ in range(N)]}


def large_odd_run(rng):
    # Odd values 1 to 99, in order: every pair of neighbours is close, so the answer is spread over many pairs.
    return {"nums": [2 * i + 1 for i in range(N)]}
