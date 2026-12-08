"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

_OPS = ["insert_front", "insert_last", "delete_front", "delete_last", "get_front", "get_rear", "is_empty", "is_full"]
_TAKES_VALUE = ("insert_front", "insert_last")


def random_ops(rng):
    # Two thousand calls of every kind, in random order, on a deque of capacity 1000.
    calls, inputs = ["MyCircularDeque"], [[1000]]
    for _ in range(2000):
        name = _OPS[rng.int(0, len(_OPS) - 1)]
        calls.append(name)
        inputs.append([rng.int(0, 1000)] if name in _TAKES_VALUE else [])
    return {"calls": calls, "inputs": inputs}


def fill_then_churn(rng):
    # Fill the deque to capacity from both ends with only the extreme values, then keep it busy at the limit.
    calls, inputs = ["MyCircularDeque"], [[1000]]
    for i in range(1000):
        calls.append("insert_front" if i % 2 else "insert_last")
        inputs.append([rng.int(0, 1) * 1000])
    churn = ["delete_front", "get_rear", "delete_last", "get_front", "is_full"]
    for i in range(999):
        name = churn[i % len(churn)]
        calls.append(name)
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
