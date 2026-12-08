# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 2000


def small_random(rng):
    s = ''.join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(5, 12)))
    t = ''.join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(2, 3)))
    return {'s': s, 't': t}


def random_text(rng):
    s = ''.join(chr(97 + rng.int(0, 2)) for _ in range(N))
    t = ''.join(chr(97 + rng.int(0, 2)) for _ in range(6))
    return {'s': s, 't': t}


def random_wide(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    t = ''.join(chr(97 + rng.int(0, 25)) for _ in range(3))
    return {'s': s, 't': t}


def never_matches(rng):
    # Only a's, and t needs a b, so no piece contains t and every piece counts.
    return {'s': 'a' * N, 't': 'ab'}


def long_pattern(rng):
    s = ''.join(chr(97 + rng.int(0, 1)) for _ in range(N))
    t = ''.join(chr(97 + rng.int(0, 1)) for _ in range(12))
    return {'s': s, 't': t}
