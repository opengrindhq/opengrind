"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
NAMES = ["ann", "bob", "cy", "dee", "eli", "fay", "gus", "hal", "ivy", "jo"]
CITIES = ["oslo", "rome", "lima", "pune", "riga", "doha", "kyiv", "oak", "elm", "nyc"]


def random_mixed(rng):
    rows = []
    for _ in range(N):
        name = NAMES[rng.int(0, 9)]
        time = rng.int(0, 1000)
        amount = rng.int(0, 2000)
        city = CITIES[rng.int(0, 9)]
        rows.append(f"{name},{time},{amount},{city}")
    return {"transactions": rows}


def crowded_names(rng):
    # Few names and a short span of time, so most records have a same-name neighbour to compare with.
    rows = []
    for _ in range(N):
        name = NAMES[rng.int(0, 2)]
        time = rng.int(0, 120)
        amount = rng.int(0, 1000)
        city = CITIES[rng.int(0, 3)]
        rows.append(f"{name},{time},{amount},{city}")
    return {"transactions": rows}


def limit_values(rng):
    # Times and amounts sit on their edges: minutes 0 and 1000, amounts 0, 1000, 1001 and 2000.
    times = [0, 1000]
    amounts = [0, 1000, 1001, 2000]
    rows = []
    for _ in range(N):
        name = NAMES[rng.int(0, 1)]
        time = times[rng.int(0, 1)]
        amount = amounts[rng.int(0, 3)]
        city = CITIES[rng.int(0, 1)]
        rows.append(f"{name},{time},{amount},{city}")
    return {"transactions": rows}
