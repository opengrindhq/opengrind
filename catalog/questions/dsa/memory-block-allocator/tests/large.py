"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_stream(rng):
    calls, inputs = ["Allocator"], [[1000]]
    for _ in range(999):
        if rng.int(0, 3) == 0:
            calls.append("free_memory")
            inputs.append([rng.int(1, 1000)])
        else:
            calls.append("allocate")
            inputs.append([rng.int(1, 40), rng.int(1, 1000)])
    return {"calls": calls, "inputs": inputs}


def fragmented_row(rng):
    calls, inputs = ["Allocator"], [[1000]]
    for owner in range(1, 501):
        calls.append("allocate")
        inputs.append([1, owner])
    for owner in range(1, 500, 2):
        calls.append("free_memory")
        inputs.append([owner])
    for _ in range(100):
        calls.append("allocate")
        inputs.append([2, rng.int(1, 1000)])
    return {"calls": calls, "inputs": inputs}
