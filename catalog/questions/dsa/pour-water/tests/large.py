"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_ground(rng):
    return {"heights": [rng.int(0, 99) for _ in range(100)], "volume": 2000, "k": rng.int(0, 99)}


def flat_ground(rng):
    # Flat ground with the drop in the middle: the water has to spread out into a pile.
    return {"heights": [0] * 100, "volume": 2000, "k": 50}


def walled_pit(rng):
    # Tall walls around a shallow pit that holds most of the water.
    heights = [99] * 100
    start = rng.int(0, 90)
    for i in range(start, start + 10):
        heights[i] = rng.int(0, 20)
    return {"heights": heights, "volume": rng.int(1500, 2000), "k": rng.int(start, start + 9)}
