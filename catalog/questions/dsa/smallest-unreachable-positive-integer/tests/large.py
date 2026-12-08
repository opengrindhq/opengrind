# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_row(rng):
    return {'arr': sorted(rng.int(1, 10_000) for _ in range(N))}


def dense_row(rng):
    # Values climb evenly from 1 to 9,999, so the scan never stops early.
    return {'arr': [1 + i * 9999 // N for i in range(N)]}


def late_gap(rng):
    # Fourteen ones make 14, then 16 leaves 15 out. The scan stops early, but a brute force walks the whole list.
    head = [1] * 14 + [16]
    tail = sorted(rng.int(16, 10_000) for _ in range(N - len(head)))
    return {'arr': head + tail}


def full_row(rng):
    # Every element at the limit. The answer is 1 because no element is 1.
    return {'arr': [10_000] * N}
