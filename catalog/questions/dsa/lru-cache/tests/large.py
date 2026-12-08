"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 200_000


def _calls(capacity, ops):
    return {"calls": ["LRUCache"] + [name for name, _ in ops], "inputs": [[capacity]] + [args for _, args in ops]}


def churn(rng):
    ops = []
    for _ in range(CALLS):
        if rng.int(0, 1) == 0:
            ops.append(("put", [rng.int(0, 10_000), rng.int(0, 100_000)]))
        else:
            ops.append(("get", [rng.int(0, 10_000)]))
    return _calls(3000, ops)


def sequential(rng):
    ops = []
    for i in range(CALLS):
        if i % 2 == 0:
            ops.append(("put", [(i // 2) % 10_001, rng.int(0, 100_000)]))
        else:
            ops.append(("get", [(i // 2) % 10_001]))
    return _calls(3000, ops)


def hot_keys(rng):
    ops = []
    for _ in range(CALLS):
        if rng.int(0, 2) == 0:
            ops.append(("put", [rng.int(0, 3500), rng.int(0, 100_000)]))
        else:
            ops.append(("get", [rng.int(0, 3500)]))
    return _calls(3000, ops)
