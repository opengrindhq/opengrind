"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_floor(rng):
    # About 100,000 spots built from small chunks that each leave every hamster a free neighbour, so the
    # answer is a real count and not -1. The last few spots are left empty.
    chunks = [".", "H.", ".H", "H.H.", ".H.H"]
    parts = []
    size = 0
    while size < 99990:
        chunk = chunks[rng.int(0, 4)]
        parts.append(chunk)
        size += len(chunk)
    return {"hamsters": "".join(parts) + "." * (100000 - size)}


def every_other(rng):
    # A hamster, a gap, a hamster, a gap, all the way down the row.
    return {"hamsters": "H." * 50000}


def one_gap_block(rng):
    # Fifty thousand hamsters in a row, one empty spot, then the rest: the first hamster has no free neighbour.
    return {"hamsters": "H" * 50000 + "." + "H" * 49999}
