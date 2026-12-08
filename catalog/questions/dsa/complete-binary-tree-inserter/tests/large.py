"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def full_start(rng):
    # A 1000-node starting tree, then 9,000 inserts, then one read of the whole tree.
    root = [rng.int(0, 5000) for _ in range(1000)]
    adds = [[rng.int(0, 5000)] for _ in range(9000)]
    return {"calls": ["CBTInserter"] + ["insert"] * 9000 + ["get_root"],
            "inputs": [[root]] + adds + [[]]}


def single_start(rng):
    # One starting node, then 9,999 inserts: the tree grows to the 10,000-call limit.
    root = [rng.int(0, 5000)]
    adds = [[rng.int(0, 5000)] for _ in range(9999)]
    return {"calls": ["CBTInserter"] + ["insert"] * 9999 + ["get_root"],
            "inputs": [[root]] + adds + [[]]}
