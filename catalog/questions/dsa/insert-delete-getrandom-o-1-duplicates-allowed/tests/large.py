"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _script(rng, count, low, high, mix, first=()):
    # mix: out of 100, the chance of an insert and of a remove; the rest are get_random calls.
    # get_random only runs while a copy is held. A remove names a value inserted at some point, so it can
    # succeed or fail.
    calls, inputs = ["RandomizedCollection"], [[]]
    copies, pool, held = {}, [], 0
    for v in first:
        calls.append("insert")
        inputs.append([v])
        copies[v] = copies.get(v, 0) + 1
        pool.append(v)
        held += 1
    for _ in range(count):
        roll = rng.int(1, 100)
        if roll <= mix[0] or not pool or (roll > mix[0] + mix[1] and held == 0):
            v = rng.int(low, high)
            calls.append("insert")
            inputs.append([v])
            copies[v] = copies.get(v, 0) + 1
            pool.append(v)
            held += 1
        elif roll <= mix[0] + mix[1]:
            v = pool[rng.int(0, len(pool) - 1)]
            calls.append("remove")
            inputs.append([v])
            if copies.get(v, 0) > 0:
                copies[v] -= 1
                held -= 1
        else:
            calls.append("get_random")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def small_mixed(rng):
    return _script(rng, 60, -8, 8, (40, 30))


def mid_mixed(rng):
    return _script(rng, 4000, -300, 300, (40, 30))


def wide(rng):
    # Values across the whole 32-bit range, with both ends inserted first.
    return _script(rng, 89_998, -2 ** 31, 2 ** 31 - 1, (55, 25), first=(-2 ** 31, 2 ** 31 - 1))


def narrow(rng):
    return _script(rng, 119_998, -100, 100, (40, 30))


def fair_skew(rng):
    # Three copies of 1 and one of 2, then five hundred draws in a row.
    calls = ["RandomizedCollection", "insert", "insert", "insert", "insert"] + ["get_random"] * 500
    inputs = [[], [1], [1], [1], [2]] + [[] for _ in range(500)]
    return {"calls": calls, "inputs": inputs}


def fair_pair(rng):
    # Two copies of 9 and one of 8, one copy of 9 taken out, then four hundred and fifty draws in a row.
    calls = ["RandomizedCollection", "insert", "insert", "insert", "remove"] + ["get_random"] * 450
    inputs = [[], [9], [9], [8], [9]] + [[] for _ in range(450)]
    return {"calls": calls, "inputs": inputs}


def scan_killer(rng):
    # Thirty thousand values fill the collection; then each step removes one copy, puts it back and asks for a
    # random value. A list searched on every call is far too slow here.
    values = list(range(-15000, 15000))
    rng.shuffle(values)
    calls, inputs = ["RandomizedCollection"], [[]]
    for v in values:
        calls.append("insert")
        inputs.append([v])
    for _ in range(30_000):
        v = values[rng.int(0, len(values) - 1)]
        calls += ["remove", "insert", "get_random"]
        inputs += [[v], [v], []]
    return {"calls": calls, "inputs": inputs}
