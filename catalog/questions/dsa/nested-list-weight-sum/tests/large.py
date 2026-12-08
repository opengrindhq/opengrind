"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def deep_chain(rng):
    # Fifty lists, each holding 199 numbers and the next list in: the innermost numbers sit 50 deep.
    inner = []
    for _ in range(50):
        level = [rng.int(-100, 100) for _ in range(199)]
        level.append(inner)
        inner = level
    return {"nested_list": inner}


def wide_grid(rng):
    # A thousand short lists of ten numbers each: shallow, but the most numbers allowed.
    return {"nested_list": [[rng.int(-100, 100) for _ in range(10)] for _ in range(1000)]}


def _block(rng, depth):
    items = []
    for _ in range(rng.int(1, 4)):
        if depth < 50 and rng.int(1, 4) == 1:
            items.append(_block(rng, depth + 1))
        else:
            items.append(rng.int(-100, 100))
    return items


def random_nest(rng):
    return {"nested_list": [_block(rng, 1) if rng.int(1, 4) == 1 else rng.int(-100, 100) for _ in range(2_500)]}
