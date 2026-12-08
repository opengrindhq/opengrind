N = 5000


def large_random(rng):
    return {'s': ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])}


def large_three_letters(rng):
    return {'s': ''.join([chr(97 + rng.int(0, 2)) for _ in range(N)])}


def large_same_letter(rng):
    return {'s': 'z' * N}
