"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 10_000


def _calls(rng, count, key_top, value_top):
    names = ["MyHashMap"]
    inputs = [[]]
    for _ in range(count):
        op = rng.int(0, 2)
        key = rng.int(0, key_top)
        if op == 0:
            names.append("put")
            inputs.append([key, rng.int(0, value_top)])
        elif op == 1:
            names.append("get")
            inputs.append([key])
        else:
            names.append("remove")
            inputs.append([key])
    return {"calls": names, "inputs": inputs}


def busy_small(rng):
    return _calls(rng, CALLS, 2_000, 1_000_000)


def spread_keys(rng):
    return _calls(rng, CALLS, 1_000_000, 1_000_000)


def small_random(rng):
    return _calls(rng, 12, 5, 9)
