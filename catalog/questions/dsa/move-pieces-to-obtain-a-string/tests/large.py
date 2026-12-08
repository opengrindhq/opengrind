"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def reachable_pieces(rng):
    # Start from a random row, then make legal moves at random. The target is where the pieces ended up.
    start = []
    for _ in range(N):
        r = rng.int(0, 5)
        start.append("L" if r == 0 else "R" if r == 1 else "_")
    cells = list(start)
    for _ in range(200_000):
        i = rng.int(0, N - 1)
        if cells[i] == "L" and i > 0 and cells[i - 1] == "_":
            cells[i - 1], cells[i] = "L", "_"
        elif cells[i] == "R" and i < N - 1 and cells[i + 1] == "_":
            cells[i + 1], cells[i] = "R", "_"
    return {"start": "".join(start), "target": "".join(cells)}


def scrambled_pieces(rng):
    # The same kind of row, with the target read backwards: every piece now faces the wrong way.
    start = []
    for _ in range(N):
        r = rng.int(0, 5)
        start.append("L" if r == 0 else "R" if r == 1 else "_")
    cells = list(start)
    for _ in range(200_000):
        i = rng.int(0, N - 1)
        if cells[i] == "L" and i > 0 and cells[i - 1] == "_":
            cells[i - 1], cells[i] = "L", "_"
        elif cells[i] == "R" and i < N - 1 and cells[i + 1] == "_":
            cells[i + 1], cells[i] = "R", "_"
    return {"start": "".join(start), "target": "".join(reversed(cells))}


def lone_right(rng):
    return {"start": "R" + "_" * (N - 1), "target": "_" * (N - 1) + "R"}


def lone_wrong(rng):
    return {"start": "_" * (N - 1) + "R", "target": "R" + "_" * (N - 1)}
