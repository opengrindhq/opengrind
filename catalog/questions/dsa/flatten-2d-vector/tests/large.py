"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def dense(rng):
    # 200 rows of up to 200 values each. Every value is read with one has_next and one next: under 10^5 calls.
    rows = [[rng.int(-500, 500) for _ in range(rng.int(0, 200))] for _ in range(200)]
    count = len(sum(rows, []))
    calls, inputs = ["Vector2D"], [[rows]]
    for _ in range(count):
        calls += ["has_next", "next"]
        inputs += [[], []]
    calls.append("has_next")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def sparse(rng):
    # Only three of the 200 rows hold values. The iterator is asked has_next 99,000 times before the first next.
    rows = [[] for _ in range(200)]
    rows[50] = [rng.int(-500, 500) for _ in range(3)]
    rows[120] = [rng.int(-500, 500) for _ in range(2)]
    rows[199] = [rng.int(-500, 500)]
    count = len(sum(rows, []))
    calls = ["Vector2D"] + ["has_next"] * 99000
    inputs = [[rows]] + [[] for _ in range(99000)]
    for _ in range(count):
        calls += ["next", "has_next"]
        inputs += [[], []]
    return {"calls": calls, "inputs": inputs}
