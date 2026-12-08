# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def small_values(rng):
    return {'arr': [rng.int(1, 4) for _ in range(N)]}


def blocks(rng):
    arr = []
    while len(arr) < N:
        value = rng.int(-1000000000, 1000000000)
        arr.extend([value] * rng.int(1, 40))
    return {'arr': arr[:N]}


def one_gap(rng):
    # Every value at the limit except one in the middle: the answer is the full length.
    arr = [1000000000] * N
    arr[N // 2] = -1000000000
    return {'arr': arr}
