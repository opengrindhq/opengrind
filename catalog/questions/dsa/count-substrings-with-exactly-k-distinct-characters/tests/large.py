N = 100000


def random_string(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {'s': ''.join(letters), 'k': rng.int(2, 5)}


def one_letter_run(rng):
    return {'s': 'a' * N, 'k': 1}


def alphabet_cycle(rng):
    # The 26 letters repeat, so every window of 26 or more letters holds all of them.
    return {'s': ''.join([chr(97 + i % 26) for i in range(N)]), 'k': 26}
