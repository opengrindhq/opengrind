"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _shuffled_cells(rng, rows, cols):
    cells = [[r, c] for r in range(1, rows + 1) for c in range(1, cols + 1)]
    rng.shuffle(cells)
    return cells


def random_grid(rng):
    return {"row": 141, "col": 141, "cells": _shuffled_cells(rng, 141, 141)}


def wide_grid(rng):
    return {"row": 2, "col": 10_000, "cells": _shuffled_cells(rng, 2, 10_000)}


def tall_grid(rng):
    return {"row": 10_000, "col": 2, "cells": _shuffled_cells(rng, 10_000, 2)}
