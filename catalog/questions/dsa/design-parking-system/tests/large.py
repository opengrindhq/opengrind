"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_lot(rng):
    calls = ["ParkingSystem"]
    # Small lots, so that some cars are turned away.
    inputs = [[rng.int(0, 300), rng.int(0, 300), rng.int(0, 300)]]
    for _ in range(rng.int(100, 1000)):
        calls.append("add_car")
        inputs.append([rng.int(1, 3)])
    return {"calls": calls, "inputs": inputs}


def full_lot(rng):
    calls = ["ParkingSystem"] + ["add_car"] * 1000
    inputs = [[1000, 1000, 1000]] + [[rng.int(1, 3)] for _ in range(1000)]
    return {"calls": calls, "inputs": inputs}


def big_only(rng):
    # Exactly as many big cars as big spaces: every car parks.
    calls = ["ParkingSystem"] + ["add_car"] * 1000
    inputs = [[1000, 0, 0]] + [[1] for _ in range(1000)]
    return {"calls": calls, "inputs": inputs}
