"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _line(rng, length, ops, span):
    # A queue of `length` values from 1 to span, then `ops` calls, each a show or an add of a value in range.
    nums = [rng.int(1, span) for _ in range(length)]
    calls = ["FirstUnique"]
    inputs = [[nums]]
    for _ in range(ops):
        if rng.int(0, 1) == 0:
            calls.append("show_first_unique")
            inputs.append([])
        else:
            calls.append("add")
            inputs.append([rng.int(1, span)])
    return {"calls": calls, "inputs": inputs}


def random_small(rng):
    return _line(rng, 12, 60, 10)


def random_full(rng):
    return _line(rng, 100000, 50000, 3000)


def distinct_then_repeats(rng):
    # 100000 distinct values up to 10^8, then 50000 calls: half show, half add a value already in the line.
    nums = rng.sample(range(1, 100000001), 100000)
    calls = ["FirstUnique"]
    inputs = [[nums]]
    for _ in range(50000):
        if rng.int(0, 1) == 0:
            calls.append("show_first_unique")
            inputs.append([])
        else:
            calls.append("add")
            inputs.append([nums[rng.int(0, 99999)]])
    return {"calls": calls, "inputs": inputs}
