"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_POUR = 10**9
LAST_ROW = 99


def top_glass(rng):
    return {"poured": MAX_POUR, "query_row": LAST_ROW, "query_glass": rng.int(0, LAST_ROW)}


def heavy_pour(rng):
    return {"poured": rng.int(10**8, MAX_POUR), "query_row": LAST_ROW, "query_glass": rng.int(0, LAST_ROW)}


def random_row(rng):
    row = rng.int(20, LAST_ROW)
    return {"poured": rng.int(0, MAX_POUR), "query_row": row, "query_glass": rng.int(0, row)}
