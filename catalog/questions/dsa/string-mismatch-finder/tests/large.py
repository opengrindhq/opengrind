# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
ALPHA = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ'
N = 100000


def random_pair(rng):
    # Random letters, then 50 positions changed to the next letter, so the mismatches are scattered.
    s1 = [ALPHA[rng.int(0, 51)] for _ in range(N)]
    s2 = list(s1)
    for i in rng.sample(list(range(N)), 50):
        s2[i] = ALPHA[(ALPHA.index(s2[i]) + 1) % 52]
    return {'s1': ''.join(s1), 's2': ''.join(s2)}


def identical_max(rng):
    # Two equal strings at the maximum length: the answer is the -1 marker.
    s = ''.join(ALPHA[rng.int(0, 51)] for _ in range(N))
    return {'s1': s, 's2': s}


def all_different(rng):
    # Every position differs.
    return {'s1': 'a' * N, 's2': 'b' * N}
