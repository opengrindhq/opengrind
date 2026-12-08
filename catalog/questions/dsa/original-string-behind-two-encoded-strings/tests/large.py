"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def nines_pattern(rng):
    # Each block skips 999 characters, and the letters sit on opposite sides of the skips.
    return {"s1": "999a" * 10, "s2": "a999" * 10}


def tokenize(rng, word):
    # Encode `word` by replacing random pieces with their lengths; two replaced pieces never sit side by side.
    out = []
    pos = 0
    last_was_number = False
    while pos < len(word):
        if not last_was_number and rng.int(0, 1) == 0:
            k = rng.int(1, min(9, len(word) - pos))
            out.append(str(k))
            pos += k
            last_was_number = True
        else:
            out.append(word[pos])
            pos += 1
            last_was_number = False
    return "".join(out)


def same_original(rng):
    word = "".join("abc"[rng.int(0, 2)] for _ in range(30))
    return {"s1": tokenize(rng, word), "s2": tokenize(rng, word)}


def random_encoded(rng, size):
    out = []
    run = 0
    for _ in range(size):
        if run < 3 and rng.int(0, 2) == 0:
            out.append(str(rng.int(1, 9)))
            run += 1
        else:
            out.append(LETTERS[rng.int(0, 25)])
            run = 0
    return "".join(out)


def random_pair(rng):
    return {"s1": random_encoded(rng, 40), "s2": random_encoded(rng, 40)}
