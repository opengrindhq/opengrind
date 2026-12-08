"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name.
Expected outputs are computed by the build, never written here."""

N = 100


def row_race(rng):
    # Player 1 fills the top row while player 2 fills the row below, one cell each in turn.
    calls = ["TicTacToe"]
    inputs = [[N]]
    for c in range(N):
        calls.append("move")
        inputs.append([0, c, 1])
        if c < N - 1:
            calls.append("move")
            inputs.append([1, c, 2])
    return {"calls": calls, "inputs": inputs}


def random_board(rng):
    # Every cell of a 100 by 100 board, in random order, with the players alternating.
    cells = [(r, c) for r in range(N) for c in range(N)]
    rng.shuffle(cells)
    calls = ["TicTacToe"] + ["move"] * (N * N)
    inputs = [[N]] + [[r, c, 1 if i % 2 == 0 else 2] for i, (r, c) in enumerate(cells)]
    return {"calls": calls, "inputs": inputs}
