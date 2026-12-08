"""Generators for large tests."""


def large_square(rng):
    return {"mat": [[rng.int(1, 100) for _ in range(100)] for _ in range(100)]}


def large_rect_wide(rng):
    return {"mat": [[rng.int(1, 100) for _ in range(100)] for _ in range(50)]}


def large_rect_tall(rng):
    return {"mat": [[rng.int(1, 100) for _ in range(50)] for _ in range(100)]}
