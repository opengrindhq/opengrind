# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_bits(rng):
    return {"values": [rng.int(0, 1) for _ in range(N)]}


def all_ones(rng):
    # Every element is at the top of its range, so every neighbouring pair clashes.
    return {"values": [1] * N}


def paired_blocks(rng):
    # Runs of two equal values that alternate, so every other pair clashes.
    return {"values": [(i // 2) % 2 for i in range(N)]}
