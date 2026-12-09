"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LEVELS = ["Year", "Month", "Day", "Hour", "Minute", "Second"]


def _stamp(rng):
    parts = [rng.int(2000, 2017), rng.int(1, 12), rng.int(1, 28), rng.int(0, 23), rng.int(0, 59), rng.int(0, 59)]
    return ":".join([str(parts[0])] + ["%02d" % p for p in parts[1:]])


def _range(rng):
    a, b = _stamp(rng), _stamp(rng)
    if b < a:
        a, b = b, a
    return [a, b, LEVELS[rng.int(0, 5)]]


def one_wide_retrieve(rng):
    ids = rng.sample(range(1, 501), 499)
    calls = ["LogSystem"] + ["put"] * 499 + ["retrieve"]
    inputs = [[]] + [[i, _stamp(rng)] for i in ids] + [["2000:06:01:00:00:00", "2017:06:01:00:00:00", "Year"]]
    return {"calls": calls, "inputs": inputs}


def mixed_calls(rng):
    kinds = ["put"] * 250 + ["retrieve"] * 250
    rng.shuffle(kinds)
    ids = rng.sample(range(1, 501), 250)
    calls, inputs = ["LogSystem"], [[]]
    for kind in kinds:
        calls.append(kind)
        inputs.append([ids.pop(), _stamp(rng)] if kind == "put" else _range(rng))
    return {"calls": calls, "inputs": inputs}


def repeated_stamps(rng):
    stamps = [_stamp(rng) for _ in range(5)]
    ids = rng.sample(range(1, 501), 400)
    calls = ["LogSystem"] + ["put"] * 400 + ["retrieve"] * 100
    inputs = [[]] + [[i, stamps[rng.int(0, 4)]] for i in ids] + [_range(rng) for _ in range(100)]
    return {"calls": calls, "inputs": inputs}
