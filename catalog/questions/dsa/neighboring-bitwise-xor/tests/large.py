"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_valid(rng):
    bits = [rng.int(0, 1) for _ in range(N - 1)]
    total = 0
    for b in bits:
        total ^= b
    # The last entry makes the XOR of every entry 0, which is what a valid derived array needs.
    bits.append(total)
    return {"derived": bits}


def all_ones(rng):
    return {"derived": [1] * N}


def random_invalid(rng):
    bits = [rng.int(0, 1) for _ in range(N - 1)]
    total = 0
    for b in bits:
        total ^= b
    # The XOR of every entry is now 1, so no original can produce this array.
    bits.append(total ^ 1)
    return {"derived": bits}
