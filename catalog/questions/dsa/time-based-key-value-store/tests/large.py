"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz0123456789"


def _text(rng, low, high):
    n = rng.int(low, high)
    return "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(n))


def _calls(ops):
    # ops are ("set", key, value, timestamp) or ("get", key, timestamp), in the order they are made.
    names, inputs = ["TimeMap"], [[]]
    for op in ops:
        names.append(op[0])
        inputs.append(list(op[1:]))
    return {"calls": names, "inputs": inputs}


def long_strings(rng):
    # Keys and values at the 100-character limit, and timestamps at both ends of the range.
    key = _text(rng, 100, 100)
    first = _text(rng, 100, 100)
    second = _text(rng, 100, 100)
    return _calls([
        ("set", key, first, 1),
        ("get", key, 1),
        ("set", key, second, 10000000),
        ("get", key, 9999999),
        ("get", key, 10000000),
    ])


def small_history(rng):
    keys = [_text(rng, 1, 2) for _ in range(3)]
    ops = []
    stamp = 0
    for _ in range(40):
        if rng.int(0, 2) == 0:
            stamp += rng.int(1, 3)
            ops.append(("set", keys[rng.int(0, 2)], _text(rng, 1, 3), stamp))
        else:
            ops.append(("get", keys[rng.int(0, 2)], rng.int(1, stamp + 2)))
    return _calls(ops)


def one_key_heavy(rng):
    # One key, a set and a get after every set, at the most calls allowed: 100,000 sets and 100,000 gets.
    ops = []
    stamp = 0
    for _ in range(100000):
        stamp += rng.int(1, 99)
        ops.append(("set", "k", str(rng.int(0, 9)), stamp))
        ops.append(("get", "k", rng.int(1, stamp)))
    return _calls(ops)


def many_keys_heavy(rng):
    # A thousand keys share the history: 100,000 sets and 100,000 gets, in time order.
    keys = ["key" + str(i) for i in range(1000)]
    ops = []
    stamp = 0
    for _ in range(100000):
        stamp += rng.int(1, 99)
        ops.append(("set", keys[rng.int(0, 999)], _text(rng, 1, 4), stamp))
        ops.append(("get", keys[rng.int(0, 999)], rng.int(1, stamp)))
    return _calls(ops)
