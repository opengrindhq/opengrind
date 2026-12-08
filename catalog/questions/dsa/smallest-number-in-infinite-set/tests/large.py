"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _calls(ops):
    # ops is a list of ("pop", None) or ("back", number), in the order they are made.
    names = ["SmallestInfiniteSet"]
    inputs = [[]]
    for op, value in ops:
        if op == "pop":
            names.append("pop_smallest")
            inputs.append([])
        else:
            names.append("add_back")
            inputs.append([value])
    return {"calls": names, "inputs": inputs}


def large_random(rng):
    ops = []
    for _ in range(1000):
        if rng.int(0, 2) == 0:
            ops.append(("back", rng.int(1, 1000)))
        else:
            ops.append(("pop", None))
    return _calls(ops)


def large_pops_then_back(rng):
    ops = [("pop", None)] * 500 + [("back", rng.int(1, 1000)) for _ in range(500)]
    return _calls(ops)


def large_all_pops(rng):
    return _calls([("pop", None)] * 1000)
