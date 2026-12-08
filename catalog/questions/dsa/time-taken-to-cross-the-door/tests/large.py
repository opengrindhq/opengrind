# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def busy_door(rng):
    arrival = []
    state = []
    t = 0
    for _ in range(100000):
        t += rng.int(0, 2)
        arrival.append(t)
        state.append(rng.int(0, 1))
    return {"arrival": arrival, "state": state}


def all_same(rng):
    # Everyone arrives at the latest allowed second; directions alternate by index.
    return {"arrival": [1000000000] * 100000, "state": [i % 2 for i in range(100000)]}


def spread_out(rng):
    arrival = []
    state = []
    t = 0
    for _ in range(100000):
        t += rng.int(1, 10000)
        arrival.append(t)
        state.append(rng.int(0, 1))
    return {"arrival": arrival, "state": state}
