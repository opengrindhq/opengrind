"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_batch(rng):
    xs = [rng.int(1, 15) for _ in range(5000)]
    ys = [rng.int(1, 15) for _ in range(5000)]
    return {"xs": xs, "ys": ys}


def full_board(rng):
    # Every one of the 225 cells appears, in shuffled order, then repeats to fill 5,000 queries.
    cells = [(x, y) for x in range(1, 16) for y in range(1, 16)]
    rng.shuffle(cells)
    picks = [cells[i % 225] for i in range(5000)]
    return {"xs": [p[0] for p in picks], "ys": [p[1] for p in picks]}


def edge_batch(rng):
    # Every query starts on the left or right edge, with the row chosen at random.
    xs = [1 if i % 2 == 0 else 15 for i in range(5000)]
    ys = [rng.int(1, 15) for _ in range(5000)]
    return {"xs": xs, "ys": ys}
