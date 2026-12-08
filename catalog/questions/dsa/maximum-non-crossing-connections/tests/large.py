# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_pairs(rng):
    a = [i * 10_000 + rng.int(0, 9_999) for i in range(N)]
    b = [i * 10_000 + rng.int(0, 9_999) for i in range(N)]
    rng.shuffle(a)
    rng.shuffle(b)
    return {'a': a, 'b': b}


def rising_pairs(rng):
    # Both arrays rise together, so every pair can stay.
    a = [i * 10_000 + 5 for i in range(N)]
    return {'a': a, 'b': list(a)}


def reverse_pairs(rng):
    # Top ends rise while bottom ends fall: every pair crosses every other, so only one can stay.
    a = [i * 10_000 for i in range(N)]
    b = [(N - 1 - i) * 10_000 for i in range(N)]
    return {'a': a, 'b': b}
