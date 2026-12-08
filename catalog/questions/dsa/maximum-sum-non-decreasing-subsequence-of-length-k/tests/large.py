# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 300


def rising_large(rng):
    # Values rise steadily and k is the full length, so every pair is a valid step and the scan does the most work.
    return {"nums": [i * 66 - 10000 for i in range(N)], "k": N}


def random_large(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)], "k": rng.int(10, 25)}


def full_length(rng):
    # k equals the array length, so the whole array must be non-decreasing; random values almost never are.
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)], "k": N}


def small_values(rng):
    # Many repeats from a small range.
    return {"nums": [rng.int(0, 5) for _ in range(N)], "k": 60}
