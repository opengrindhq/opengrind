N = 100_000


def random_mix(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    shifts = [[rng.int(0, 1), rng.int(0, 10 ** 9)] for _ in range(N)]
    return {'s': s, 'shifts': shifts}


def left_heavy(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    shifts = [[0, rng.int(0, 10 ** 9)] for _ in range(N)]
    return {'s': s, 'shifts': shifts}


def max_total(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    shifts = [[1, 10 ** 9] for _ in range(N)]
    return {'s': s, 'shifts': shifts}
