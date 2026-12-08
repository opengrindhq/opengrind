# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 50000


def random_pair(rng):
    s1 = ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])
    s2 = ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])
    return {'s1': s1, 's2': s2}


def low_vs_high(rng):
    # The first string uses only a to m, the second only n to z: every letter is uncommon.
    s1 = ''.join([chr(97 + rng.int(0, 12)) for _ in range(N)])
    s2 = ''.join([chr(110 + rng.int(0, 12)) for _ in range(N)])
    return {'s1': s1, 's2': s2}


def same_letters(rng):
    # Two identical long strings: no letter is uncommon.
    return {'s1': 'k' * N, 's2': 'k' * N}


def skewed_pair(rng):
    # Almost all a, with one b in the first string: the answer is just b.
    return {'s1': 'a' * (N - 1) + 'b', 's2': 'a' * N}
