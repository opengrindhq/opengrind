# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_text(rng):
    letters = [chr(97 + rng.int(0, 4)) for _ in range(N)]
    return {'s': ''.join(letters), 'k': rng.int(0, 5)}


def abcde_cycle(rng):
    return {'s': 'abcde' * (N // 5), 'k': 5}


def repeated_letters(rng):
    return {'s': 'a' * N, 'k': 0}
