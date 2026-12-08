"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _script(rng, count, low, high, mix, first=()):
    # mix: out of 100, the chance of an insert and of a remove; the rest are get_random calls.
    # A remove only names a value that was inserted at some point, and get_random only runs on a non-empty set.
    calls, inputs = ["RandomizedSet"], [[]]
    present, pool = set(), []
    for v in first:
        calls.append("insert")
        inputs.append([v])
        present.add(v)
        pool.append(v)
    for _ in range(count):
        roll = rng.int(1, 100)
        if roll <= mix[0] or not pool or (roll > mix[0] + mix[1] and not present):
            v = rng.int(low, high)
            calls.append("insert")
            inputs.append([v])
            present.add(v)
            pool.append(v)
        elif roll <= mix[0] + mix[1]:
            v = pool[rng.int(0, len(pool) - 1)]
            calls.append("remove")
            inputs.append([v])
            present.discard(v)
        else:
            calls.append("get_random")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def mixed_ops(rng):
    return _script(rng, 120_000, -100, 100, (40, 30))


def wide_values(rng):
    # Values across the whole 32-bit range, with both ends inserted first.
    return _script(rng, 89_998, -2 ** 31, 2 ** 31 - 1, (55, 25), first=(-2 ** 31, 2 ** 31 - 1))


def scan_killer(rng):
    # 20,000 values fill the set, then every step removes one, puts it back and asks for a random value.
    # A list searched on each call is far too slow here.
    values = list(range(20_000))
    rng.shuffle(values)
    calls, inputs = ["RandomizedSet"], [[]]
    for v in values:
        calls.append("insert")
        inputs.append([v])
    for _ in range(40_000):
        v = values[rng.int(0, len(values) - 1)]
        calls.append("remove")
        inputs.append([v])
        calls.append("insert")
        inputs.append([v])
        calls.append("get_random")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def spread_check(rng):
    # Five values, then three hundred draws in a row: a fair pick returns every one of them.
    values = [-2 ** 31, -7, 0, 13, 2 ** 31 - 1]
    rng.shuffle(values)
    calls = ["RandomizedSet"] + ["insert"] * 5 + ["get_random"] * 300
    inputs = [[]] + [[v] for v in values] + [[] for _ in range(300)]
    return {"calls": calls, "inputs": inputs}
