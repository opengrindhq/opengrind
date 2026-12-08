MOVES = 'RPS'


def random_max(rng):
    first = ''
    for _ in range(100):
        first += MOVES[rng.int(0, 2)]
    second = ''
    for _ in range(100):
        second += MOVES[rng.int(0, 2)]
    return {'k': rng.int(10 ** 11, 10 ** 12), 'first': first, 'second': second}


def coprime_max(rng):
    first = ''
    for _ in range(97):
        first += MOVES[rng.int(0, 2)]
    second = ''
    for _ in range(100):
        second += MOVES[rng.int(0, 2)]
    return {'k': rng.int(5 * 10 ** 11, 10 ** 12), 'first': first, 'second': second}


def k_max(rng):
    first = ''
    for _ in range(100):
        first += MOVES[rng.int(0, 2)]
    second = ''
    for _ in range(100):
        second += MOVES[rng.int(0, 2)]
    return {'k': 10 ** 12, 'first': first, 'second': second}
