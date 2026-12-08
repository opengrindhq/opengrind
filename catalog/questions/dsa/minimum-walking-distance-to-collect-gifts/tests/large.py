N = 100000


def scatter_large(rng):
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(0, 1000000000))
    positions = sorted(seen)
    rng.shuffle(positions)
    return {'positions': positions, 'k': 3}


def crowd_large(rng):
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(0, 1000000000))
    positions = sorted(seen)
    rng.shuffle(positions)
    return {'positions': positions, 'k': 50000}


def all_gifts_large(rng):
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(0, 1000000000))
    positions = sorted(seen)
    rng.shuffle(positions)
    return {'positions': positions, 'k': N}
