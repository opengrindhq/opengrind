"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LINES = 200_000
MAX_LEN = 1_000_000


def random_word(rng, k):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(k))


def many_lines(rng):
    # Up to 4 letters per line plus a newline keeps the text under 10^6 characters; some lines are empty.
    return {"text": "\n".join(random_word(rng, rng.int(0, 4)) for _ in range(LINES))}


def long_tenth_line(rng):
    head = "\n".join(random_word(rng, 5) for _ in range(9)) + "\n"
    return {"text": head + "x" * (MAX_LEN - len(head))}


def long_first_line(rng):
    tail = "\n" + "\n".join(random_word(rng, 6) for _ in range(12))
    return {"text": "y" * (MAX_LEN - len(tail)) + tail}
