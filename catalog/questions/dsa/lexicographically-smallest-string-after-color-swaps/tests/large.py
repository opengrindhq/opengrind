N = 100_000


def colour_string(rng):
    # Thirteen black and thirteen white, in a random order.
    letters = list('B' * 13 + 'W' * 13)
    rng.shuffle(letters)
    return ''.join(letters)


def random_mix(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'s': s, 'colors': colour_string(rng)}


def one_colour(rng):
    # Every letter is white, so no swap is allowed and the answer is the input.
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'s': s, 'colors': 'W' * 26}


def descending_run(rng):
    # The alphabet falls from z to a again and again.
    s = ''.join(chr(122 - i % 26) for i in range(N))
    return {'s': s, 'colors': colour_string(rng)}
