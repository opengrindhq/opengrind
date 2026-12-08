"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

ALL_OPS = ["get", "add_at_head", "add_at_tail", "add_at_index", "delete_at_index"]


def _calls(rng, count, index_hi, ops):
    calls, inputs = ["MyLinkedList"], [[]]
    for _ in range(count):
        op = ops[rng.int(0, len(ops) - 1)]
        if op == "add_at_index":
            args = [rng.int(0, index_hi), rng.int(0, 1000)]
        elif op in ("add_at_head", "add_at_tail"):
            args = [rng.int(0, 1000)]
        else:
            args = [rng.int(0, index_hi)]
        calls.append(op)
        inputs.append(args)
    return {"calls": calls, "inputs": inputs}


def random_ops_small(rng):
    return _calls(rng, 200, 10, ALL_OPS)


def random_ops_full(rng):
    return _calls(rng, 2000, 1000, ALL_OPS)


def tail_heavy(rng):
    return _calls(rng, 2000, 1000, ["add_at_tail", "add_at_tail", "add_at_tail", "delete_at_index", "get"])
