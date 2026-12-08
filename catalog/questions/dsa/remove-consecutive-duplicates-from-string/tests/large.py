ALPHA = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ'
N = 100_000


def random_letters(rng):
    return {'s': ''.join(ALPHA[rng.int(0, 51)] for _ in range(N))}


def letter_runs(rng):
    # Runs of 1 to 9 letters, so the answer is much shorter than the input.
    parts = []
    total = 0
    while total < N:
        run = min(rng.int(1, 9), N - total)
        parts.append(ALPHA[rng.int(0, 51)] * run)
        total += run
    return {'s': ''.join(parts)}


def all_same(rng):
    # One letter repeated to the limit: the answer is a single letter.
    return {'s': 'z' * N}
