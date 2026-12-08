"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 35


def big_additive(rng):
    # An additive sequence grown until its digits nearly fill the 35 characters.
    a, b = rng.int(1, 999), rng.int(1, 999)
    parts = [str(a), str(b)]
    length = len(parts[0]) + len(parts[1])
    while True:
        a, b = b, a + b
        digits = str(b)
        if length + len(digits) > LIMIT:
            break
        parts.append(digits)
        length += len(digits)
    return {"num": "".join(parts)}


def big_additive_broken(rng):
    # The same kind of string with its last digit changed, so the final sum usually fails.
    text = big_additive(rng)["num"]
    flipped = "0" if text[-1] != "0" else "1"
    return {"num": text[:-1] + flipped}


def zeros(rng):
    return {"num": "0" * LIMIT}


def random_digits(rng):
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(LIMIT))}
