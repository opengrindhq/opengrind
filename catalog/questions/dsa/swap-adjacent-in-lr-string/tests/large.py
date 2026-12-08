"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _random_letters(rng):
    cells = []
    for _ in range(N):
        pick = rng.int(0, 2)
        if pick == 0:
            cells.append("X")
        elif pick == 1:
            cells.append("L")
        else:
            cells.append("R")
    return cells


def _allowed_moves(rng, cells, moves):
    # Apply random allowed swaps: an X before an L, or an R before an X.
    for _ in range(moves):
        i = rng.int(0, N - 2)
        if cells[i] == "X" and cells[i + 1] == "L":
            cells[i], cells[i + 1] = "L", "X"
        elif cells[i] == "R" and cells[i + 1] == "X":
            cells[i], cells[i + 1] = "X", "R"
    return cells


def random_true(rng):
    start = _random_letters(rng)
    result = _allowed_moves(rng, list(start), 60_000)
    return {"start": "".join(start), "result": "".join(result)}


def random_false(rng):
    start = _random_letters(rng)
    result = _allowed_moves(rng, list(start), 60_000)
    # Swapping the first L with the first R keeps the counts but changes the order of the letters.
    a = result.index("L")
    b = result.index("R")
    result[a], result[b] = result[b], result[a]
    return {"start": "".join(start), "result": "".join(result)}


def slide_far(rng):
    # One L at the far right has to slide all the way to the left end.
    return {"start": "X" * (N - 1) + "L", "result": "L" + "X" * (N - 1)}
