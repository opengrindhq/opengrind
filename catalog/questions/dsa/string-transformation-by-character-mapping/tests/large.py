# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

ALPHA = 'abcdefghijklmnopqrstuvwxyz'
N = 100000


def random_permuted(rng):
    # Source letters are random; the target relabels the alphabet with a random permutation.
    source = ''.join(ALPHA[rng.int(0, 25)] for _ in range(N))
    letters = list(ALPHA)
    rng.shuffle(letters)
    table = dict(zip(ALPHA, letters))
    target = ''.join(table[c] for c in source)
    return {'source': source, 'target': target}


def halved_alphabet(rng):
    # Each letter goes to a letter in the first half of the alphabet, so the target never uses the second half.
    source = ''.join(ALPHA[rng.int(0, 25)] for _ in range(N))
    target = ''.join(ALPHA[(ord(c) - 97) // 2] for c in source)
    return {'source': source, 'target': target}


def random_pair(rng):
    # Two independent random strings: almost surely no consistent letter mapping.
    source = ''.join(ALPHA[rng.int(0, 25)] for _ in range(N))
    target = ''.join(ALPHA[rng.int(0, 25)] for _ in range(N))
    return {'source': source, 'target': target}
