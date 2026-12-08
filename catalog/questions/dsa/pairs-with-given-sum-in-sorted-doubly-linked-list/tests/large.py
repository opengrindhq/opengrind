"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_list(rng):
    values = sorted(rng.sample(list(range(1, 1_000_001)), N))
    return {"values": values, "k": rng.int(1, 2_000_000)}


def consecutive_list(rng):
    # Every value from 1 to 100,000, so the target 100,001 pairs each value with its mirror.
    return {"values": list(range(1, N + 1)), "k": N + 1}


def even_list(rng):
    # Only even values and an odd target: no two values can add up to it.
    values = [2 * x for x in sorted(rng.sample(list(range(1, 500_001)), N))]
    return {"values": values, "k": 1_999_999}
