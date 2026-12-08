"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

SIDE = 200


def random_grid(rng):
    return {"img": [[rng.int(0, 255) for _ in range(SIDE)] for _ in range(SIDE)]}


def gradient(rng):
    # Brightness rises along each diagonal and wraps at 255, so every pixel is different from its neighbours.
    return {"img": [[(r + c) % 256 for c in range(SIDE)] for r in range(SIDE)]}


def checker(rng):
    return {"img": [[255 if (r + c) % 2 else 0 for c in range(SIDE)] for r in range(SIDE)]}
