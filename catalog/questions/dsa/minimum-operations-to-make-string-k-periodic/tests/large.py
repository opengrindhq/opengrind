# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 20000


def random_big(rng):
    # Random letters everywhere, groups of every 7th position.
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {'s': s, 'letters': letters, 'k': 7}


def k_one_big(rng):
    # Only a and b in the string, one single group of every position.
    s = ''.join(chr(97 + rng.int(0, 1)) for _ in range(N))
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {'s': s, 'letters': letters, 'k': 1}


def half_big(rng):
    # k equals n, and the letters only cover a to m, so many positions must change.
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    letters = [chr(97 + rng.int(0, 12)) for _ in range(N)]
    return {'s': s, 'letters': letters, 'k': N}
