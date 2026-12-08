"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 1000


def _word(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(5))


def _ids(rng):
    ids = list(range(1, N + 1))
    rng.shuffle(ids)
    return ids


def random_stream(rng):
    inputs = [[N]] + [[i, _word(rng)] for i in _ids(rng)]
    return {"calls": ["OrderedStream"] + ["insert"] * N, "inputs": inputs}


def reverse_stream(rng):
    inputs = [[N]] + [[N - i, chr(97 + i % 26) * 5] for i in range(N)]
    return {"calls": ["OrderedStream"] + ["insert"] * N, "inputs": inputs}


def same_stream(rng):
    inputs = [[N]] + [[i, "qqqqq"] for i in _ids(rng)]
    return {"calls": ["OrderedStream"] + ["insert"] * N, "inputs": inputs}
