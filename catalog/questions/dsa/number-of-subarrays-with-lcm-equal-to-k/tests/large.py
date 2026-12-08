"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000
DIVISORS = [d for d in range(1, 841) if 840 % d == 0]


def big_divisors(rng):
    # Every element divides 840, so many subarrays reach exactly 840.
    return {"nums": [DIVISORS[rng.int(0, len(DIVISORS) - 1)] for _ in range(N)], "k": 840}


def big_random(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(1, 1000)}


def big_ones(rng):
    # Every subarray has least common multiple 1, so every subarray counts.
    return {"nums": [1] * N, "k": 1}
