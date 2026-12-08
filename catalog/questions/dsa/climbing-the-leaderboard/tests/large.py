# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

BOARD = 10_000
GAMES = 1_000
TOP = 1_000_000_000


def random_board(rng):
    board = [rng.int(0, TOP) for _ in range(BOARD)]
    board.sort(reverse=True)
    scores = [rng.int(0, TOP) for _ in range(GAMES)]
    scores.sort()
    return {"leaderboard": board, "scores": scores}


def small_range_board(rng):
    # Only 201 possible scores, so the board repeats heavily.
    board = [rng.int(0, 200) for _ in range(BOARD)]
    board.sort(reverse=True)
    scores = [rng.int(0, 200) for _ in range(GAMES)]
    scores.sort()
    return {"leaderboard": board, "scores": scores}


def spread_board(rng):
    # Game scores climb in steps of a million, from 0 up to 999,000,000.
    board = [rng.int(0, TOP) for _ in range(BOARD)]
    board.sort(reverse=True)
    scores = [i * 1_000_000 for i in range(GAMES)]
    return {"leaderboard": board, "scores": scores}


def full_board(rng):
    # Every score at the limit, so every rank is 1.
    return {"leaderboard": [TOP] * BOARD, "scores": [TOP] * GAMES}
