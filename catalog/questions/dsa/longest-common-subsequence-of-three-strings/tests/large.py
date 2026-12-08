# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_binary(rng):
    # Only two letters, so long shared runs are common.
    def word():
        return ''.join('ab'[rng.int(0, 1)] for _ in range(100))
    return {'a': word(), 'b': word(), 'c': word()}


def random_letters(rng):
    def word():
        return ''.join(chr(97 + rng.int(0, 25)) for _ in range(100))
    return {'a': word(), 'b': word(), 'c': word()}


def full_length(rng):
    # Every string at the length limit with the same letter: the answer is 100.
    return {'a': 'a' * 100, 'b': 'a' * 100, 'c': 'a' * 100}
