# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

SIZE = 300

SHAPES = [
    [[1, 0, 1], [1, 1, 1], [1, 0, 1]],
    [[1, 1, 1], [0, 1, 0], [1, 1, 1]],
    [[1, 1, 1], [0, 1, 0], [0, 1, 0]],
]


def random_grid(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(SIZE)] for _ in range(SIZE)]}


def stamp_lattice(rng, flips):
    # Letters sit on a lattice with one zero column and row between neighbours, so each one stands alone.
    grid = [[0] * SIZE for _ in range(SIZE)]
    for top in range(0, SIZE - 3, 4):
        for left in range(0, SIZE - 3, 4):
            k = rng.int(0, 3)
            if k == 0:
                continue
            shape = SHAPES[k - 1]
            for dr in range(3):
                for dc in range(3):
                    grid[top + dr][left + dc] = shape[dr][dc]
    # Stray 1s may land inside a letter or beside one, which changes the answer.
    for _ in range(flips):
        grid[rng.int(0, SIZE - 1)][rng.int(0, SIZE - 1)] = 1
    return {"grid": grid}


def letter_lattice(rng):
    return stamp_lattice(rng, 0)


def letter_noise(rng):
    return stamp_lattice(rng, 2000)
