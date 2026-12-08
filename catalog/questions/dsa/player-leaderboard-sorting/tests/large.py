# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_players(rng):
    names = []
    for _ in range(N):
        length = rng.int(1, 10)
        names.append(''.join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {'names': names, 'scores': [rng.int(0, 10_000) for _ in range(N)]}


def tied_scores(rng):
    # Every player on the top score, so only the names decide the order.
    names = []
    for _ in range(N):
        length = rng.int(1, 10)
        names.append(''.join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {'names': names, 'scores': [10_000] * N}


def shared_names(rng):
    # Few distinct names, so many players share a name and only the scores differ.
    pool = ['ann', 'bo', 'cy', 'dee']
    return {'names': [pool[rng.int(0, 3)] for _ in range(N)], 'scores': [rng.int(0, 100) for _ in range(N)]}
