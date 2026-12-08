"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _name(prefix, i):
    # Distinct lowercase names of five letters: the prefix, then four base-26 letters that spell i.
    letters = []
    for _ in range(4):
        i, r = divmod(i, 26)
        letters.append(chr(97 + r))
    return prefix + "".join(letters)


def deep_chain(rng):
    # One line of heirs, each the only child of the one before: the deepest family the limits allow.
    calls, inputs = ["Succession"], [["king"]]
    prev = "king"
    for i in range(1, 99_991):
        cur = _name("n", i)
        calls.append("birth")
        inputs.append([prev, cur])
        prev = cur
    calls.append("get_inheritance_order")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def balanced_family(rng):
    # A complete family in the shape of a heap: child i hangs under parent (i - 1) // 2.
    calls, inputs = ["Succession"], [["king"]]
    for i in range(1, 99_001):
        p = (i - 1) // 2
        parent = "king" if p == 0 else _name("n", p)
        calls.append("birth")
        inputs.append([parent, _name("n", i)])
    calls.append("get_inheritance_order")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def random_family(rng):
    # Births under random living members, deaths of random members, and ten reports spread through the calls.
    calls, inputs = ["Succession"], [["king"]]
    names = ["king"]
    dead = set()
    reports = 0
    for _ in range(99_000):
        r = rng.int(0, 9)
        if r < 6:
            parent = names[rng.int(0, len(names) - 1)]
            while parent in dead:
                parent = names[rng.int(0, len(names) - 1)]
            child = _name("n", len(names))
            names.append(child)
            calls.append("birth")
            inputs.append([parent, child])
        elif r < 9:
            victim = names[rng.int(0, len(names) - 1)]
            dead.add(victim)
            calls.append("death")
            inputs.append([victim])
        elif reports < 10:
            reports += 1
            calls.append("get_inheritance_order")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def all_dead(rng):
    # A long line of heirs who all die, so the last report is empty.
    names = ["king"]
    calls, inputs = ["Succession"], [["king"]]
    prev = "king"
    for i in range(1, 49_991):
        cur = _name("n", i)
        names.append(cur)
        calls.append("birth")
        inputs.append([prev, cur])
        prev = cur
    for name in names:
        calls.append("death")
        inputs.append([name])
    calls.append("get_inheritance_order")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}
