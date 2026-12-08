"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALL_LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def _pick(rng, n, alphabet):
    return "".join([alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n)])


def random_letters(rng):
    return {"s": _pick(rng, 100, ALL_LETTERS)}


def few_keys(rng):
    # Only a handful of keys, in both capitals and small letters, so many neighbours share a key.
    return {"s": _pick(rng, 100, "mMnNo")}


def one_key(rng):
    # One letter in random capitals: every neighbour is the same key, so there are no switches.
    return {"s": _pick(rng, 100, "kK")}
