"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_web(rng):
    # Every name gets a weight, and each equation is the ratio of two weights, so all equations agree.
    names = ["v" + str(i) for i in range(12)]
    weight = [rng.int(1, 10) for _ in names]
    equations, values = [], []
    for _ in range(20):
        a = rng.int(0, 11)
        b = (a + rng.int(1, 11)) % 12
        equations.append([names[a], names[b]])
        values.append(weight[a] / weight[b])
    queries = []
    for _ in range(20):
        queries.append([names[rng.int(0, 11)], names[rng.int(0, 11)]])
    return {"equations": equations, "values": values, "queries": queries}


def long_chain(rng):
    names = ["c" + str(i) for i in range(21)]
    equations, values = [], []
    for i in range(20):
        equations.append([names[i], names[i + 1]])
        values.append(rng.int(1, 80) / 4.0)
    queries = []
    for _ in range(20):
        queries.append([names[rng.int(0, 20)], names[rng.int(0, 20)]])
    return {"equations": equations, "values": values, "queries": queries}


def star_hub(rng):
    spokes = ["s" + str(i) for i in range(20)]
    equations = [["hub", s] for s in spokes]
    values = [20.0 if rng.int(0, 1) == 1 else 0.05 for _ in spokes]
    queries = []
    for _ in range(20):
        queries.append([spokes[rng.int(0, 19)], spokes[rng.int(0, 19)]])
    return {"equations": equations, "values": values, "queries": queries}
