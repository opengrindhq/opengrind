# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_mix(rng):
    x = rng.int(2, 10_000)
    y = rng.int(0, x - 1)
    return {"nums": [rng.int(0, 10_000) for _ in range(N)], "x": x, "y": y}


def rising_steps(rng):
    # Numbers climb steadily from 0 to 9,999 with a tiny gap between x and y, so the answer is small.
    return {"nums": [i * 10_000 // N for i in range(N)], "x": 10_000, "y": 9_998}


def flat_top(rng):
    # Every number at the limit with the smallest step: the answer is near 10,000.
    return {"nums": [10_000] * N, "x": 2, "y": 1}
