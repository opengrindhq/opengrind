"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

N = 2000
CALLS = 2000
NAMES = ["lock", "unlock", "upgrade"]


def _session(rng, parent):
    calls = ["TreeLocks"]
    inputs = [[parent]]
    for _ in range(CALLS):
        calls.append(NAMES[rng.int(0, 2)])
        inputs.append([rng.int(0, N - 1), rng.int(1, 3)])
    return {"calls": calls, "inputs": inputs}


def random_tree(rng):
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    return _session(rng, parent)


def chain_tree(rng):
    parent = [-1] + list(range(0, N - 1))
    return _session(rng, parent)
