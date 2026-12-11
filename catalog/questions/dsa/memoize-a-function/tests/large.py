"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _calls(ops):
    calls = ["Memoizer"]
    inputs = [[]]
    for n in ops:
        if n is None:
            calls.append("compute_count")
            inputs.append([])
        else:
            calls.append("call")
            inputs.append([n])
    return {"calls": calls, "inputs": inputs}


def random_calls(rng):
    ops = []
    for _ in range(1000):
        ops.append(rng.int(0, 1000))
        ops.append(None)
    return _calls(ops)


def climbing(rng):
    ops = []
    for n in range(1001):
        ops.append(n)
        if n % 2 == 1:
            ops.append(None)
    return _calls(ops)


def falling(rng):
    ops = [1000, None]
    for n in range(999, 500, -1):
        ops.append(n)
        ops.append(None)
    return _calls(ops)
