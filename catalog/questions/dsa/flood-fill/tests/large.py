"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 50


def full_grid(rng):
    return {"image": [[1] * M for _ in range(M)], "sr": 25, "sc": 25, "color": 65535}


def random_grid(rng):
    image = [[rng.int(0, 2) for _ in range(M)] for _ in range(M)]
    return {"image": image, "sr": rng.int(0, M - 1), "sc": rng.int(0, M - 1), "color": rng.int(0, 65535)}


def snake(rng):
    # Every even row is a full run of 1s, joined to the next one at alternating ends: one long winding region.
    image = [[0] * M for _ in range(M)]
    for r in range(0, M, 2):
        for c in range(M):
            image[r][c] = 1
    for r in range(1, M, 2):
        end = M - 1 if (r // 2) % 2 == 0 else 0
        image[r][end] = 1
    return {"image": image, "sr": 0, "sc": 0, "color": 2}
