"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

SIZE = 49
MID = SIZE // 2


def _on_letter(r, c):
    return (r <= MID and c in (r, SIZE - 1 - r)) or (c == MID and r >= MID)


def random_grid(rng):
    return {"grid": [[rng.int(0, 2) for _ in range(SIZE)] for _ in range(SIZE)]}


def noisy_letter(rng):
    # The letter mostly holds 1 and the background mostly holds 2, with about one cell in ten changed at random.
    grid = []
    for r in range(SIZE):
        row = []
        for c in range(SIZE):
            base = 1 if _on_letter(r, c) else 2
            row.append(rng.int(0, 2) if rng.int(1, 10) == 1 else base)
        grid.append(row)
    return {"grid": grid}


def all_two(rng):
    return {"grid": [[2] * SIZE for _ in range(SIZE)]}
