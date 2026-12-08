"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence by name. Expected outputs are computed by the build, never written here."""

LETTERS = [chr(97 + i) for i in range(26)]


def _word(rng, length):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def _calls(constructor_args, pairs):
    calls = ["Encrypter"] + [name for name, _ in pairs]
    inputs = [constructor_args] + [args for _, args in pairs]
    return {"calls": calls, "inputs": inputs}


def full_alphabet(rng):
    # All 26 keys with random two-letter codes, 100 random dictionary words, and 200 calls alternating
    # between long encryptions and decryptions of encrypted dictionary words.
    values = [_word(rng, 2) for _ in LETTERS]
    code = dict(zip(LETTERS, values))
    words = set()
    while len(words) < 100:
        words.add(_word(rng, rng.int(1, 100)))
    dictionary = sorted(words)

    def encrypt_word(w):
        return "".join(code[c] for c in w)

    pairs = []
    for i in range(200):
        if i % 2 == 0:
            pairs.append(("encrypt", [_word(rng, 2000)]))
        else:
            pairs.append(("decrypt", [encrypt_word(dictionary[rng.int(0, 99)])]))
    return _calls([LETTERS, values, dictionary], pairs)


def shared_codes(rng):
    # Every key has the same code, so every word of a given length matches the same decryption.
    words = set()
    while len(words) < 100:
        words.add(_word(rng, rng.int(1, 100)))
    dictionary = sorted(words)
    pairs = []
    for _ in range(200):
        pairs.append(("decrypt", ["aa" * rng.int(1, 100)]))
    return _calls([LETTERS, ["aa"] * 26, dictionary], pairs)


def long_words(rng):
    # One dictionary word and 200 encryptions of the longest allowed input.
    values = [_word(rng, 2) for _ in LETTERS]
    pairs = [("encrypt", [_word(rng, 2000)]) for _ in range(200)]
    return _calls([LETTERS, values, [_word(rng, 100)]], pairs)
