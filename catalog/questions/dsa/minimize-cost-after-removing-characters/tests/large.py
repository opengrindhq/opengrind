# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_text(rng):
    # Letters drawn at random, with a random number of removals allowed.
    return {'s': ''.join(LETTERS[rng.int(0, 25)] for _ in range(N)), 'm': rng.int(0, N)}


def skewed_text(rng):
    # Almost every letter is 'a', with ten other letters at the end.
    tail = ''.join(LETTERS[rng.int(1, 25)] for _ in range(10))
    return {'s': 'a' * (N - 10) + tail, 'm': rng.int(0, N // 2)}


def full_text(rng):
    # One letter repeated at the limit, with no removals: the largest possible cost.
    return {'s': 'a' * N, 'm': 0}
