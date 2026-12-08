N = 200000


def large_small_values(rng):
    return {'arr': [rng.int(0, 2) for _ in range(N)]}


def large_ramp(rng):
    return {'arr': list(range(N))}


def large_random(rng):
    arr = [rng.int(0, 1000000000) for _ in range(N)]
    arr[0] = 0
    arr[1] = 1000000000
    return {'arr': arr}
