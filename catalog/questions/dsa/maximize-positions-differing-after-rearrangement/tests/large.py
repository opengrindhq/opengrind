# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected answers are computed by the build, never written here.
N = 100_000


def random_string(rng):
    return {'s': ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def dominant_string(rng):
    # One letter fills 60% of the string, so some of its copies must stay in place.
    letters = ['a'] * 60_000 + [chr(98 + rng.int(0, 24)) for _ in range(40_000)]
    rng.shuffle(letters)
    return {'s': ''.join(letters)}


def same_letter(rng):
    # Every letter is the same, so nothing can change.
    return {'s': 'q' * N}
