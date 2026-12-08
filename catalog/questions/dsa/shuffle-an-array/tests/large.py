"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def fair_three(rng):
    # Three values, 240 shuffles in a row: a fair shuffle reaches all six orders.
    return {"calls": ["Solution"] + ["shuffle"] * 240, "inputs": [[[1, 2, 3]]] + [[]] * 240}


def long_run(rng):
    # 50 distinct values; about 3 calls in 100 are reset, the rest are shuffle.
    values = [i * 7 - 170 for i in range(50)]
    calls, inputs = ["Solution"], [[values]]
    for _ in range(390):
        if rng.int(1, 100) <= 3:
            calls.append("reset")
        else:
            calls.append("shuffle")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def all_shuffles(rng):
    values = [i * 3 - 75 for i in range(50)]
    return {"calls": ["Solution"] + ["shuffle"] * 300, "inputs": [[values]] + [[]] * 300}


def even_three(rng):
    # Three values shuffled 9,999 times: a fair shuffle gives each of the six orders about a sixth of them.
    return {"calls": ["Solution"] + ["shuffle"] * 9999, "inputs": [[[1, 2, 3]]] + [[]] * 9999}
