"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

_LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng):
    length = rng.int(1, 20)
    return "".join(_LETTERS[rng.int(0, 25)] for _ in range(length))


def _step(rng, calls, inputs):
    kind = rng.int(0, 2)
    if kind == 0:
        calls.append("visit")
        inputs.append([_word(rng)])
    elif kind == 1:
        calls.append("back")
        inputs.append([rng.int(1, 100)])
    else:
        calls.append("forward")
        inputs.append([rng.int(1, 100)])


def random_session(rng):
    calls = ["BrowserHistory"]
    inputs = [[_word(rng)]]
    for _ in range(rng.int(20, 200)):
        _step(rng, calls, inputs)
    return {"calls": calls, "inputs": inputs}


def max_session(rng):
    calls = ["BrowserHistory"]
    inputs = [[_word(rng)]]
    for _ in range(5000):
        _step(rng, calls, inputs)
    return {"calls": calls, "inputs": inputs}


def deep_history(rng):
    # Build a long history first, then walk most of the way back and forward again.
    calls = ["BrowserHistory"]
    inputs = [[_word(rng)]]
    for _ in range(100):
        calls.append("visit")
        inputs.append([_word(rng)])
    for _ in range(50):
        calls.append("back")
        inputs.append([rng.int(1, 100)])
    for _ in range(30):
        calls.append("forward")
        inputs.append([rng.int(1, 100)])
    return {"calls": calls, "inputs": inputs}
