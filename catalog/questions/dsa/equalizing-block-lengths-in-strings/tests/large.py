N = 100_000


def random_string(rng):
    # Each letter is a or b at random, so the blocks vary in length.
    return {'s': ''.join('ab'[rng.int(0, 1)] for _ in range(N))}


def long_then_flip(rng):
    # One block of 99,999 letters a, then a single b.
    return {'s': 'a' * (N - 1) + 'b'}


def staircase(rng):
    # Blocks of length 1, 2, 3, ... alternating a and b, cut at the limit.
    parts = []
    total = 0
    length = 1
    letter = 'a'
    while total < N:
        take = min(length, N - total)
        parts.append(letter * take)
        total += take
        length += 1
        letter = 'b' if letter == 'a' else 'a'
    return {'s': ''.join(parts)}
