"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Lengths stay at the limit of 4 * 10^4 and values within 0 to 10^9."""


def random_values(rng):
    return {"arr": [rng.int(0, 10**9) for _ in range(40000)]}


def zigzag_large(rng):
    # Low and high values alternate, so every neighbouring pair is a rise or a fall in turn: the whole array is one run.
    return {"arr": [rng.int(0, 1000) if i % 2 == 0 else rng.int(10**9 - 1000, 10**9) for i in range(40000)]}


def small_values(rng):
    # Only 0, 1 and 2: equal neighbours are common, so runs stay short.
    return {"arr": [rng.int(0, 2) for _ in range(40000)]}
