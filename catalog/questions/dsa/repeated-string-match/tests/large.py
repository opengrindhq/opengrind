"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _letters(rng, count):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(count))


def big_random_match(rng):
    # b is a window of three copies of a that starts inside the first copy and runs into the next ones.
    a = _letters(rng, 6000)
    offset = rng.int(1, 5999)
    return {"a": a, "b": (a * 3)[offset:offset + N]}


def big_no_answer(rng):
    # a only ever has a and b next to each other, so a b that starts with "aa" can never appear.
    return {"a": "ab" * 5000, "b": "aa" + _letters(rng, N - 2)}


def big_single_letter(rng):
    # The largest possible answer: b needs every one of its 10,000 letters from its own copy of a.
    return {"a": "z", "b": "z" * N}
