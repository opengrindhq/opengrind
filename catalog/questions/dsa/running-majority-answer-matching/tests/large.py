"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

ROWS = 2000
COLS = 100


def random_grid(rng):
    return {"sheets": [[rng.int(0, 4) for _ in range(COLS)] for _ in range(ROWS)]}


def drift_grid(rng):
    # Answers drift slowly across the questions, with some skips.
    return {"sheets": [[0 if (i * j) % 7 == 0 else ((i + j) // 3) % 4 + 1 for j in range(COLS)] for i in range(ROWS)]}


def full_grid(rng):
    # Every answer is 4: every sheet matches every question.
    return {"sheets": [[4] * COLS for _ in range(ROWS)]}
