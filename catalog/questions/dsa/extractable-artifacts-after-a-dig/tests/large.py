"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
BLOCKS = N // 2
STRIPS_PER_ROW = N // 4
MAX_DIG = 100_000


def big_blocks(rng):
    # The site is cut into 2 by 2 blocks; each chosen block holds one artifact: the whole block, its top row or one cell.
    chosen = rng.sample(list(range(BLOCKS * BLOCKS)), 50_000)
    artifacts = []
    cells_of = []
    for b in chosen:
        r0, c0 = 2 * (b // BLOCKS), 2 * (b % BLOCKS)
        shape = rng.int(0, 2)
        if shape == 0:
            artifacts.append([r0, c0, r0 + 1, c0 + 1])
            cells_of.append([[r0, c0], [r0, c0 + 1], [r0 + 1, c0], [r0 + 1, c0 + 1]])
        elif shape == 1:
            artifacts.append([r0, c0, r0, c0 + 1])
            cells_of.append([[r0, c0], [r0, c0 + 1]])
        else:
            artifacts.append([r0, c0, r0, c0])
            cells_of.append([[r0, c0]])
    # Every other artifact is fully dug; a few random cells are dug on top of that.
    dig = []
    for k in range(0, len(artifacts), 2):
        dig.extend(cells_of[k])
    taken = set((r, c) for r, c in dig)
    for x in rng.sample(list(range(N * N)), 20_000):
        if len(dig) >= MAX_DIG:
            break
        cell = (x // N, x % N)
        if cell not in taken:
            taken.add(cell)
            dig.append([cell[0], cell[1]])
    return {"n": N, "artifacts": artifacts, "dig": dig}


def row_strips(rng):
    # Horizontal strips of four cells, laid end to end along rows; no two overlap.
    strips = rng.sample(list(range(N * STRIPS_PER_ROW)), 100_000)
    artifacts = []
    for s in strips:
        r, k = s // STRIPS_PER_ROW, s % STRIPS_PER_ROW
        artifacts.append([r, 4 * k, r, 4 * k + 3])
    dig = []
    taken = set()
    for a in artifacts[:20_000]:
        for c in range(a[1], a[3] + 1):
            dig.append([a[0], c])
            taken.add((a[0], c))
    for x in rng.sample(list(range(N * N)), 20_000):
        if len(dig) >= MAX_DIG:
            break
        cell = (x // N, x % N)
        if cell not in taken:
            taken.add(cell)
            dig.append([cell[0], cell[1]])
    return {"n": N, "artifacts": artifacts, "dig": dig}


def scattered_singles(rng):
    # One-cell artifacts at random cells; the dig reaches 60,000 of them plus some empty cells.
    cells = rng.sample(list(range(N * N)), 100_000)
    artifacts = [[c // N, c % N, c // N, c % N] for c in cells]
    order = list(cells)
    rng.shuffle(order)
    dig = [[c // N, c % N] for c in order[:60_000]]
    taken = set(order[:60_000])
    artifact_cells = set(cells)
    for x in rng.sample(list(range(N * N)), 40_000):
        if len(dig) >= 100_000:
            break
        if x not in taken and x not in artifact_cells:
            taken.add(x)
            dig.append([x // N, x % N])
    return {"n": N, "artifacts": artifacts, "dig": dig}
