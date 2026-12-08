# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_encoding(rng):
    # Random letters, about half with a repeat marker, up to about 90,000 characters.
    parts = []
    length = 0
    while length < 90000:
        letter = rng.int(1, 26)
        token = str(letter) + ('#' if letter >= 10 else '')
        if rng.int(0, 1) == 0:
            token += '[' + str(rng.int(1, 1000000000)) + ']'
        parts.append(token)
        length += len(token)
    return {'s': ''.join(parts)}


def max_repeats(rng):
    # Every letter carries the largest repeat count, so the totals reach the top of the range.
    parts = []
    for _ in range(6000):
        letter = rng.int(1, 26)
        parts.append(str(letter) + ('#' if letter >= 10 else '') + '[1000000000]')
    return {'s': ''.join(parts)}


def alphabet_cycle(rng):
    # Every letter in order, over and over, with no repeat markers, close to the length limit.
    parts = []
    length = 0
    letter = 1
    while length < 99000:
        token = str(letter) + ('#' if letter >= 10 else '')
        parts.append(token)
        length += len(token)
        letter = letter % 26 + 1
    return {'s': ''.join(parts)}
