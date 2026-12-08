"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_a_miss(rng):
    # The haystack is all a's. The needle is 5,000 a's followed by a b, which never appears.
    return {"haystack": "a" * 10000, "needle": "a" * 5000 + "b"}


def random_text(rng):
    # A random text over a, b and c, with a slice of it taken out as the needle.
    letters = "abc"
    text = "".join(letters[rng.int(0, 2)] for _ in range(10000))
    start = rng.int(0, 9000)
    length = rng.int(20, 40)
    return {"haystack": text, "needle": text[start:start + length]}
