N = 100_000


def big_cycle(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    words = [letters[i] + letters[(i + 1) % N] for i in range(N)]
    rng.shuffle(words)
    return {'words': words}


def big_broken(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    words = [letters[i] + letters[(i + 1) % N] for i in range(N)]
    words[0] = 'ab'
    rng.shuffle(words)
    return {'words': words}


def big_two_islands(rng):
    half = 50_000
    words = []
    for lo, hi in ((97, 109), (110, 122)):
        letters = [chr(rng.int(lo, hi)) for _ in range(half)]
        words += [letters[i] + letters[(i + 1) % half] for i in range(half)]
    rng.shuffle(words)
    return {'words': words}
