# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def random_full(rng):
    # A 1000 by 1000 city with 100,000 people on random cells, plus the tower and the start.
    cells = rng.sample(list(range(1000000)), N + 2)
    return {"height": 1000, "width": 1000, "tower_row": cells[0] // 1000, "tower_col": cells[0] % 1000, "start_row": cells[1] // 1000, "start_col": cells[1] % 1000, "people_row": [v // 1000 for v in cells[2:]], "people_col": [v % 1000 for v in cells[2:]]}


def corner_pair(rng):
    # Tower in one corner, start in the opposite corner, people spread across the whole city.
    cells = rng.sample(list(range(1, 999999)), N)
    return {"height": 1000, "width": 1000, "tower_row": 0, "tower_col": 0, "start_row": 999, "start_col": 999, "people_row": [v // 1000 for v in cells], "people_col": [v % 1000 for v in cells]}


def dense_block(rng):
    # Tower in the middle, start in the top-left corner, people on a shuffled set of cells.
    cells = [v for v in range(1000000) if v != 0 and v != 500500]
    rng.shuffle(cells)
    cells = cells[:N]
    return {"height": 1000, "width": 1000, "tower_row": 500, "tower_col": 500, "start_row": 0, "start_col": 0, "people_row": [v // 1000 for v in cells], "people_col": [v % 1000 for v in cells]}
