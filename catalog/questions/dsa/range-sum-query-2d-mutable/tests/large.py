"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 200
CALLS = 5000


def _matrix(rng):
    return [[rng.int(-1000, 1000) for _ in range(N)] for _ in range(N)]


def _cell(rng):
    return [rng.int(0, N - 1), rng.int(0, N - 1), rng.int(-1000, 1000)]


def _rect(rng):
    r1 = rng.int(0, N - 1)
    r2 = rng.int(r1, N - 1)
    c1 = rng.int(0, N - 1)
    c2 = rng.int(c1, N - 1)
    return [r1, c1, r2, c2]


def _sequence(rng, plan):
    # plan holds "u" for an update and "s" for a rectangle sum, in call order.
    calls, inputs = ["NumMatrix"], [[_matrix(rng)]]
    for kind in plan:
        if kind == "u":
            calls.append("update")
            inputs.append(_cell(rng))
        else:
            calls.append("sum_region")
            inputs.append(_rect(rng))
    return {"calls": calls, "inputs": inputs}


def random_mix(rng):
    plan = ["u" if rng.int(0, 1) else "s" for _ in range(CALLS)]
    return _sequence(rng, plan)


def query_heavy(rng):
    plan = ["s"] * 4990 + ["u"] * 10
    rng.shuffle(plan)
    return _sequence(rng, plan)


def update_heavy(rng):
    plan = ["u"] * 4990 + ["s"] * 10
    rng.shuffle(plan)
    return _sequence(rng, plan)
