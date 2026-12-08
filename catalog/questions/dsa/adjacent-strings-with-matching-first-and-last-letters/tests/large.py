N = 100000


def random_words(rng):
    words = []
    for _ in range(N):
        length = rng.int(1, 100)
        words.append(''.join(chr(97 + rng.int(0, 2)) for _ in range(length)))
    return {'words': words}


def shared_ends(rng):
    # Every word starts and ends with the same letter, so every pair matches.
    first = chr(97 + rng.int(0, 25))
    words = []
    for _ in range(N):
        middle = ''.join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(0, 98)))
        words.append(first + middle + first)
    return {'words': words}


def longest_words(rng):
    # Every word is 100 letters long, with a or b at each end chosen at random.
    words = []
    for _ in range(N):
        first = 'ab'[rng.int(0, 1)]
        last = 'ab'[rng.int(0, 1)]
        words.append(first + 'x' * 98 + last)
    return {'words': words}
