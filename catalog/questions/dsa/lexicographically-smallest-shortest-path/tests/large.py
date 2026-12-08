"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_walk(rng):
    moves = []
    for _ in range(N):
        moves.append('ENSW'[rng.int(0, 3)])
    return {'moves': ''.join(moves)}


def drift_west_south(rng):
    moves = []
    for _ in range(N):
        moves.append('WWWSSNE'[rng.int(0, 6)])
    return {'moves': ''.join(moves)}


def balanced_row(rng):
    letters = ['N'] * 25000 + ['S'] * 25000 + ['E'] * 25000 + ['W'] * 25000
    rng.shuffle(letters)
    return {'moves': ''.join(letters)}


def all_east(rng):
    return {'moves': 'E' * N}
