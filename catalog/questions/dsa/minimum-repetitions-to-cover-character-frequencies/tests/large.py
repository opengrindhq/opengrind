# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def all_same(rng):
    return {"s": "a" * 100000, "n": 1}


def two_letters(rng):
    return {"s": "a" * 99999 + "b", "n": 2}


def random_text(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    return {"s": s, "n": rng.int(26, 5000)}


def random_short(rng):
    length = rng.int(20, 200)
    s = "".join(chr(97 + rng.int(0, 4)) for _ in range(length))
    return {"s": s, "n": rng.int(5, 40)}
