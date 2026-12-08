"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LETTERS_AND_SPACE = LETTERS + " "


def random_key_message(rng):
    # Every letter appears in the key; the rest of the key and the whole message are random.
    perm = list(LETTERS)
    rng.shuffle(perm)
    key = perm + [LETTERS[rng.int(0, 25)] for _ in range(1974)]
    rng.shuffle(key)
    message = "".join(LETTERS_AND_SPACE[rng.int(0, 26)] for _ in range(2000))
    return {"key": "".join(key), "message": message}


def run_of_letter(rng):
    # The key starts with a shuffled alphabet, then one letter repeats until it reaches the limit.
    perm = list(LETTERS)
    rng.shuffle(perm)
    key = "".join(perm) + perm[0] * 1974
    message = "".join(LETTERS[rng.int(0, 25)] for _ in range(2000))
    return {"key": key, "message": message}


def spaced_key(rng):
    # A shuffled alphabet with spaces scattered through it to reach the limit.
    perm = list(LETTERS)
    rng.shuffle(perm)
    key = list("".join(perm))
    while len(key) < 2000:
        key.insert(rng.int(0, len(key)), " ")
    message = "".join(LETTERS_AND_SPACE[rng.int(0, 26)] for _ in range(2000))
    return {"key": "".join(key), "message": message}
