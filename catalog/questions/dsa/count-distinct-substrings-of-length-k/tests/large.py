N = 100_000


def random_text(rng):
    letters = []
    for _ in range(N):
        letters.append(chr(97 + rng.int(0, 25)))
    return {'password': ''.join(letters), 'k': 100}


def periodic_text(rng):
    pattern = [chr(97 + rng.int(0, 25)) for _ in range(7)]
    letters = [pattern[i % 7] for i in range(N)]
    return {'password': ''.join(letters), 'k': 100}


def same_letter(rng):
    return {'password': 'q' * N, 'k': 100}
