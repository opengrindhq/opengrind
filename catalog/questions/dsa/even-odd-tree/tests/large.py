"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _level_values(rng, level, width):
    # Odd values rise on even levels; even values fall on odd levels. Distinct, so the order is strict.
    if level % 2 == 0:
        return sorted(2 * i - 1 for i in rng.sample(range(1, 500_001), width))
    return sorted((2 * i for i in rng.sample(range(1, 500_001), width)), reverse=True)


def _complete_levels(rng):
    # A complete tree of N nodes, filled left to right. Level order is the array, with no gaps.
    levels, count, level = [], 0, 0
    while count < N:
        width = min(2 ** level, N - count)
        levels.append(_level_values(rng, level, width))
        count += width
        level += 1
    return levels


def deep_chain(rng):
    # One node per level: a single path of N nodes, each child on the left. Parity alternates with the level.
    values = []
    for level in range(N):
        if level % 2 == 0:
            values.append(2 * rng.int(0, 499_999) + 1)
        else:
            values.append(2 * rng.int(1, 500_000))
    root = [values[0]]
    for v in values[1:]:
        root.extend([v, None])
    while root and root[-1] is None:
        root.pop()
    return {"root": root}


def wide_levels(rng):
    return {"root": [v for level in _complete_levels(rng) for v in level]}


def wide_levels_swapped(rng):
    # The same tree, but two neighbours on level 15 trade places, so that level rises instead of falls.
    levels = _complete_levels(rng)
    deep = levels[15]
    k = rng.int(0, len(deep) - 2)
    deep[k], deep[k + 1] = deep[k + 1], deep[k]
    return {"root": [v for level in levels for v in level]}
