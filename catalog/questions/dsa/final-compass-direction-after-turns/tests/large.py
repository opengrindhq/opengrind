N = 100000


def random_moves(rng):
    return {'moves': ''.join('L' if rng.int(0, 1) == 0 else 'R' for _ in range(N))}


def all_left(rng):
    return {'moves': 'L' * N}


def mostly_right(rng):
    return {'moves': 'R' * (N - 3) + 'LLL'}
