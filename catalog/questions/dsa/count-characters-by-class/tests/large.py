"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
POOL = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 \t\n.,!?#"


def random_stream(rng):
    body = "".join(POOL[rng.int(0, len(POOL) - 1)] for _ in range(N - 6))
    return {"text": body + "$" + "xyz 9"}


def all_letters(rng):
    return {"text": "a" * 99_999 + "$"}


def whitespace_long(rng):
    return {"text": "\t \n" * 33_332 + "1$"}
