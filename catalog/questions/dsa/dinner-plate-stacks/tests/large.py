"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _session(capacity, ops):
    calls = ["DinnerPlates"]
    inputs = [[capacity]]
    for kind, arg in ops:
        calls.append(kind)
        inputs.append([] if kind == "pop" else [arg])
    return {"calls": calls, "inputs": inputs}


def churn_cap_one(rng):
    # Capacity 1: every plate is its own stack, so the stacks pile up and the row gets long.
    ops = []
    for _ in range(150000):
        r = rng.int(0, 9)
        if r < 6:
            ops.append(("push", rng.int(1, 20000)))
        elif r < 8:
            ops.append(("pop", 0))
        else:
            ops.append(("pop_at_stack", rng.int(0, 100000)))
    return _session(1, ops)


def churn_cap_three(rng):
    # Mixed calls on a small capacity: holes open and close all over the row.
    ops = []
    for _ in range(180000):
        r = rng.int(0, 9)
        if r < 5:
            ops.append(("push", rng.int(1, 20000)))
        elif r < 8:
            ops.append(("pop", 0))
        else:
            ops.append(("pop_at_stack", rng.int(0, 2000)))
    return _session(3, ops)


def full_drain(rng):
    # Plates at the value limit, pushed in a row and then taken back out.
    ops = [("push", rng.int(19990, 20000)) for _ in range(100000)]
    tail = [("pop", 0) for _ in range(99000)] + [("pop_at_stack", rng.int(0, 9)) for _ in range(1000)]
    rng.shuffle(tail)
    return _session(20000, ops + tail)
