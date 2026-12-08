"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name.
Expected outputs are computed by the build, never written here."""


def ring_walk(rng):
    # The snake laps the outer ring of a 10 by 10 board, eating food placed on the way.
    lap = ["R"] * 9 + ["D"] * 9 + ["L"] * 9 + ["U"] * 9
    moves = [lap[i % len(lap)] for i in range(10000)]
    calls = ["SnakeGame"] + ["move"] * 10000
    inputs = [[10, 10, [[0, 9], [9, 9], [9, 0], [5, 5]]]] + [[d] for d in moves]
    return {"calls": calls, "inputs": inputs}


def random_walk(rng):
    # Random directions on a 10 by 10 board; the snake usually crashes early.
    dirs = ["U", "D", "L", "R"]
    calls = ["SnakeGame"] + ["move"] * 10000
    inputs = [[10, 10, [[9, 9]]]] + [[dirs[rng.int(0, 3)]] for _ in range(10000)]
    return {"calls": calls, "inputs": inputs}
