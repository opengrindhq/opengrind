def random_field(rng):
    cells = [[r, c] for r in range(100) for c in range(100)]
    picks = rng.sample(cells, 5002)
    return {"height": 100, "width": 100, "squirrel": picks[0], "tree": picks[1], "nuts": picks[2:]}


def corner_field(rng):
    # The tree and the squirrel sit in opposite corners, so every trip is long.
    cells = [[r, c] for r in range(100) for c in range(100) if [r, c] not in ([0, 0], [99, 99])]
    nuts = rng.sample(cells, 5000)
    return {"height": 100, "width": 100, "squirrel": [99, 99], "tree": [0, 0], "nuts": nuts}
