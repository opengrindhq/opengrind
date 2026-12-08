"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are random here, so the checker validates them instead of the build."""


def thin_strip(rng):
    calls, inputs = ["Solution"], [[1, 10000]]
    for _ in range(1000):
        calls.append("flip")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def square_mixed(rng):
    calls, inputs = ["Solution"], [[10000, 10000]]
    for _ in range(1000):
        calls.append("reset" if rng.int(1, 50) == 1 else "flip")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def one_row_three(rng):
    calls, inputs = ["Solution"], [[1, 3]]
    for _ in range(400):
        calls += ["flip", "reset"]
        inputs += [[], []]
    return {"calls": calls, "inputs": inputs}


def mixed_grid(rng):
    calls, inputs = ["Solution"], [[50, 40]]
    for _ in range(300):
        calls.append("reset" if rng.int(1, 30) == 1 else "flip")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
