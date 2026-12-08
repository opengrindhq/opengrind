"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _drain(v1, v2):
    calls = ["ZigzagIterator"]
    inputs = [[v1, v2]]
    for _ in range(len(v1) + len(v2)):
        calls += ["has_next", "next"]
        inputs += [[], []]
    calls.append("has_next")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def balanced_random(rng):
    v1 = [rng.int(-1000000, 1000000) for _ in range(1000)]
    v2 = [rng.int(-1000000, 1000000) for _ in range(1000)]
    return _drain(v1, v2)


def skewed_lengths(rng):
    v1 = [rng.int(-500, 500) for _ in range(1000)]
    v2 = [rng.int(-500, 500)]
    return _drain(v1, v2)


def extreme_values(rng):
    v1 = [-2147483648 if rng.int(0, 1) == 0 else 2147483647 for _ in range(1000)]
    v2 = [-2147483648 if rng.int(0, 1) == 0 else 2147483647 for _ in range(1000)]
    return _drain(v1, v2)
