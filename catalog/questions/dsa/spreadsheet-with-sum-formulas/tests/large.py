"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
CALLS = 9_000


def _cell(rng):
    return chr(65 + rng.int(0, 25)) + str(rng.int(1, ROWS))


def _term(rng):
    return _cell(rng) if rng.int(0, 1) == 0 else str(rng.int(0, 100_000))


def mixed_session(rng):
    # A 1000-row sheet with a mix of sets, resets and sum formulas over random cells.
    calls, inputs = ["Spreadsheet"], [[ROWS]]
    for _ in range(CALLS):
        kind = rng.int(0, 9)
        if kind < 4:
            calls.append("set_cell")
            inputs.append([_cell(rng), rng.int(0, 100_000)])
        elif kind < 5:
            calls.append("reset_cell")
            inputs.append([_cell(rng)])
        else:
            calls.append("get_value")
            inputs.append(["=" + _term(rng) + "+" + _term(rng)])
    return {"calls": calls, "inputs": inputs}


def read_heavy(rng):
    # Fill about two thousand cells with values near the limit, then read sums of far-apart cells.
    calls, inputs = ["Spreadsheet"], [[ROWS]]
    for _ in range(2_000):
        calls.append("set_cell")
        inputs.append([_cell(rng), rng.int(99_000, 100_000)])
    for _ in range(CALLS - 2_000):
        calls.append("get_value")
        inputs.append(["=" + _cell(rng) + "+" + _cell(rng)])
    return {"calls": calls, "inputs": inputs}
