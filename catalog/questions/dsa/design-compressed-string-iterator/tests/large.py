"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
OPS = ["next", "has_next"]


def _calls(s, ops):
    return {"calls": ["StringIterator"] + ops, "inputs": [[s]] + [[] for _ in ops]}


def random_runs(rng):
    s = ""
    while True:
        letter = LETTERS[rng.int(0, 51)]
        count = str(rng.int(1, 1000000000))
        if len(s) + 1 + len(count) > 1000:
            break
        s += letter + count
    return _calls(s, OPS * 50)


def max_length_counts(rng):
    s = "".join(LETTERS[rng.int(0, 51)] + "1000000000" for _ in range(90))
    return _calls(s, OPS * 50)


def single_huge_run(rng):
    s = LETTERS[rng.int(0, 51)] + str(rng.int(999999000, 1000000000))
    return _calls(s, ["next"] * 99 + ["has_next"])
