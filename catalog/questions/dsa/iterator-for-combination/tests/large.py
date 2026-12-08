"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng):
    return "".join(sorted(rng.sample(list(ALPHABET), 15)))


def _calls(characters, k, method_calls):
    return {"calls": ["CombinationIterator"] + method_calls, "inputs": [[characters, k]] + [[] for _ in method_calls]}


def large_seven(rng):
    return _calls(_letters(rng), 7, ["next", "has_next"] * 3000)


def large_five(rng):
    return _calls(_letters(rng), 5, ["next"] * 3003 + ["has_next"])


def large_ten(rng):
    return _calls(_letters(rng), 10, ["next", "has_next"] * 3003)
