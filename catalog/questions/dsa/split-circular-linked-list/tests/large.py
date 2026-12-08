N = 10000


def random_list(rng):
    return {'values': [rng.int(-10**9, 10**9) for _ in range(N)]}


def rising_list(rng):
    return {'values': [i * 3 - 15000 for i in range(N)]}


def alternating_limits(rng):
    return {'values': [10**9 if i % 2 == 0 else -10**9 for i in range(N)]}
