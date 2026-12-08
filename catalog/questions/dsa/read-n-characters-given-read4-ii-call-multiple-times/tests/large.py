"""Generators for the long files. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name, as the calls and inputs of a class test. Expected outputs are computed by the build."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz0123456789-"


def _text(rng, length):
    return "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(length))


def _reads(text, sizes):
    return {"calls": ["Solution"] + ["read"] * len(sizes), "inputs": [[text]] + [[n, n] for n in sizes]}


def random_reads(rng):
    return _reads(_text(rng, 2000), [rng.int(0, 9) for _ in range(500)])


def big_file(rng):
    return _reads(_text(rng, 100000), [rng.int(1, 200) for _ in range(900)])


def small_reads(rng):
    return _reads(_text(rng, 3000), [rng.int(0, 5) for _ in range(1000)])
