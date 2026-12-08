"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10


def random_grid(rng):
    # A shuffled grid holding every value from 0 to 99, then 2 * N * N calls about random values, with both methods.
    values = list(range(N * N))
    rng.shuffle(values)
    grid = [values[r * N:(r + 1) * N] for r in range(N)]
    calls, inputs = ["NeighborSum"], [[grid]]
    for _ in range(2 * N * N):
        calls.append("adjacent_sum" if rng.int(0, 1) == 0 else "diagonal_sum")
        inputs.append([values[rng.int(0, N * N - 1)]])
    return {"calls": calls, "inputs": inputs}


def row_major(rng):
    # Values 0 to 99 laid out row by row, and every value asked about in order by both methods.
    grid = [[r * N + c for c in range(N)] for r in range(N)]
    calls, inputs = ["NeighborSum"], [[grid]]
    for value in range(N * N):
        calls.append("adjacent_sum")
        inputs.append([value])
        calls.append("diagonal_sum")
        inputs.append([value])
    return {"calls": calls, "inputs": inputs}
