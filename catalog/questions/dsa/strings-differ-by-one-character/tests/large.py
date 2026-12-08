N = 10_000
L = 20


def random_strings(rng):
    # Random words: almost surely no two differ in exactly one place.
    return {"strings": ["".join(chr(97 + rng.int(0, 25)) for _ in range(L)) for _ in range(N)]}


def one_change(rng):
    # Random words, plus one word changed in one place from an earlier word: exactly one close pair.
    base = ["".join(chr(97 + rng.int(0, 25)) for _ in range(L)) for _ in range(N - 1)]
    src = base[rng.int(0, N - 2)]
    pos = rng.int(0, L - 1)
    new_letter = chr(97 + (ord(src[pos]) - 97 + 1) % 26)
    strings = base + [src[:pos] + new_letter + src[pos + 1:]]
    rng.shuffle(strings)
    return {"strings": strings}


def all_same(rng):
    # Every entry equal: no two different strings, so the answer is false.
    word = "".join(chr(97 + rng.int(0, 25)) for _ in range(L))
    return {"strings": [word] * N}
