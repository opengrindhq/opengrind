"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def half_ones(rng):
    # Two words of fifty 1s each, so the target is the longest allowed: 100 characters.
    return {"nums": ["1" * 50, "1" * 50], "target": "1" * 100}


def many_ones(rng):
    # One hundred words that are all 1: every ordered pair of different positions works.
    return {"nums": ["1"] * 100, "target": "11"}


def random_words(rng):
    # One hundred digit strings of random length up to 50, none with a leading zero. The target joins two of them.
    words = []
    for _ in range(100):
        length = rng.int(1, 50)
        words.append(str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(length - 1)))
    first, second = rng.int(0, 99), rng.int(0, 99)
    return {"nums": words, "target": words[first] + words[second]}


def random_target(rng):
    # Short digit strings, and a target of random length that is almost never the join of two of them.
    words = []
    for _ in range(100):
        length = rng.int(1, 3)
        words.append(str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(length - 1)))
    length = rng.int(2, 100)
    target = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(length - 1))
    return {"nums": words, "target": target}
