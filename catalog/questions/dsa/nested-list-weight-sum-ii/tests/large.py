"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def mixed_big(rng):
    budget = [10_000]  # whole numbers still allowed

    def block(depth):
        items = []
        for _ in range(rng.int(1, 60)):
            if budget[0] == 0:
                break
            if depth < 50 and rng.int(1, 3) == 1:
                items.append(block(depth + 1))
            else:
                budget[0] -= 1
                items.append(rng.int(-100, 100))
        return items

    return {"nested_list": block(1)}


def deep_chain(rng):
    # Fifty lists, each holding one whole number and the next list down.
    chain = [rng.int(-100, 100)]
    for _ in range(49):
        chain = [rng.int(-100, 100), chain]
    return {"nested_list": chain}


def wide_extremes(rng):
    # Ten thousand whole numbers, each at one of the two limits, all at the top level.
    return {"nested_list": [rng.int(0, 1) * 200 - 100 for _ in range(10_000)]}
