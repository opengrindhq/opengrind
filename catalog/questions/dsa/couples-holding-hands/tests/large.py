"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_thirty(rng):
    # Thirty couples, shuffled at random.
    row = list(range(60))
    rng.shuffle(row)
    return {"row": row}


def one_loop_thirty(rng):
    # Every couple is linked to the next through the seat pairs: one loop of thirty couples.
    return {"row": list(range(1, 60)) + [0]}


def paired_blocks(rng):
    # Fifteen blocks of four seats. Each block holds two couples split across its two seat pairs,
    # so the blocks are separate loops of two couples. The blocks are shuffled.
    blocks = [[4 * b, 4 * b + 2, 4 * b + 1, 4 * b + 3] for b in range(15)]
    rng.shuffle(blocks)
    row = []
    for block in blocks:
        row += block
    return {"row": row}
