# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_string(rng):
    return {'s': ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def periodic_string(rng):
    # One shuffled alphabet, repeated: runs of distinct letters separated by repeats.
    letters = [chr(97 + i) for i in range(26)]
    rng.shuffle(letters)
    block = ''.join(letters)
    return {'s': (block * (N // 26 + 1))[:N]}


def single_letter_run(rng):
    # Mostly q with some r, so almost every letter repeats.
    return {'s': ''.join('q' if rng.int(0, 9) > 0 else 'r' for _ in range(N))}
