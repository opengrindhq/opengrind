"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_moves(rng):
    # 100 moves, each of size 1 to 10, going left or right at random.
    moves = []
    for _ in range(100):
        step = rng.int(1, 10)
        moves.append(step if rng.int(0, 1) == 0 else -step)
    return {"nums": moves}


def back_and_forth(rng):
    # The ant steps out and back 50 times, so it returns to the boundary at every second move.
    return {"nums": [1, -1] * 50}
