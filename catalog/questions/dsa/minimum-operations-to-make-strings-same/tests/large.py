def _row(rng, n):
    cells = ['a' if rng.int(0, 1) == 0 else 'b' for _ in range(n - 1)]
    cells.append('_')
    rng.shuffle(cells)
    return ''.join(cells)


def random_pair(rng):
    return {"initial": _row(rng, 12), "target": _row(rng, 12)}


def alternating_max(rng):
    # Letters alternate; the slot starts at the front and finishes at the back.
    return {"initial": "_" + "ab" * 5 + "a", "target": "ab" * 5 + "a" + "_"}


def all_a_max(rng):
    # Every letter is the same, so only the slot's position differs.
    return {"initial": "a" * 11 + "_", "target": "_" + "a" * 11}
