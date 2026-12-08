# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 200_000


def random_ring(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def rising_ring(rng):
    # Values rise steadily from 0 to 999 across the whole ring.
    return {"nums": [i * 1000 // N for i in range(N)]}


def full_ring(rng):
    # Every value at the limit.
    return {"nums": [1000] * N}
