"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

ROWS = 100
COLS = 100
OPS = 500
MAX_VALUE = 10**9


def _span(rng, size):
    a = rng.int(0, size - 1)
    b = rng.int(0, size - 1)
    return min(a, b), max(a, b)


def _program(rng, rect, nested):
    calls = ["SubrectangleQueries"]
    inputs = [[rect]]
    for _ in range(OPS):
        if rng.int(0, 2) == 0:
            if nested:
                # Every block reaches toward the middle, so many updates cover the same cells.
                r1, r2 = rng.int(0, ROWS // 2 - 1), rng.int(ROWS // 2, ROWS - 1)
                c1, c2 = rng.int(0, COLS // 2 - 1), rng.int(COLS // 2, COLS - 1)
            else:
                r1, r2 = _span(rng, ROWS)
                c1, c2 = _span(rng, COLS)
            calls.append("update_subrectangle")
            inputs.append([r1, c1, r2, c2, rng.int(1, MAX_VALUE)])
        else:
            calls.append("get_value")
            inputs.append([rng.int(0, ROWS - 1), rng.int(0, COLS - 1)])
    return {"calls": calls, "inputs": inputs}


def random_ops(rng):
    rect = [[rng.int(1, MAX_VALUE) for _ in range(COLS)] for _ in range(ROWS)]
    return _program(rng, rect, nested=False)


def full_grid(rng):
    rect = [[MAX_VALUE] * COLS for _ in range(ROWS)]
    return _program(rng, rect, nested=False)


def nested_stack(rng):
    rect = [[rng.int(1, 9) for _ in range(COLS)] for _ in range(ROWS)]
    return _program(rng, rect, nested=True)
