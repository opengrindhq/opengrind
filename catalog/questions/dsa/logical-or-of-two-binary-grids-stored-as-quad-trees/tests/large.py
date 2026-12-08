"""Generators for the random tests. Each takes the harness's seeded `rng` and returns the arguments by name.
A tree is built directly, so a 512 by 512 grid never has to be listed cell by cell."""


def random_quad(rng, depth):
    # A leaf about one time in three, otherwise four children, down to the given depth.
    if depth == 0 or rng.int(0, 2) == 0:
        return rng.int(0, 1)
    return [random_quad(rng, depth - 1) for _ in range(4)]


def random_small(rng):
    return {"tree1": random_quad(rng, 3), "tree2": random_quad(rng, 3)}


def random_big(rng):
    return {"tree1": random_quad(rng, 9), "tree2": random_quad(rng, 9)}


def ones_vs_random(rng):
    return {"tree1": 1, "tree2": random_quad(rng, 9)}
