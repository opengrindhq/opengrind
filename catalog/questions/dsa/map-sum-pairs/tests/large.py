"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence:
the class name first, then the calls, with their arguments. Expected outputs are computed by the build,
never written here."""

LETTERS = "abc"


def _word(rng, lo, hi):
    return "".join(LETTERS[rng.int(0, 2)] for _ in range(rng.int(lo, hi)))


def _stream(calls, inputs):
    return {"calls": ["MapSum"] + calls, "inputs": [[]] + inputs}


def random_stream(rng):
    calls, inputs = [], []
    for _ in range(50):
        if rng.int(1, 2) == 1:
            calls.append("insert")
            inputs.append([_word(rng, 1, 50), rng.int(1, 1000)])
        else:
            calls.append("sum")
            inputs.append([_word(rng, 1, 4)])
    return _stream(calls, inputs)


def long_keys(rng):
    stem = "q" * 49
    calls, inputs = [], []
    for i in range(25):
        calls.append("insert")
        inputs.append([stem + chr(97 + i), rng.int(1, 1000)])
    for prefix in (stem, stem + "a", "q" * 50, "q"):
        calls.append("sum")
        inputs.append([prefix])
    return _stream(calls, inputs)


def one_key_repeated(rng):
    key = "m" * 50
    calls, inputs = [], []
    for _ in range(25):
        calls.append("insert")
        inputs.append([key, rng.int(1, 1000)])
    for length in range(1, 26):
        calls.append("sum")
        inputs.append(["m" * length])
    return _stream(calls, inputs)
