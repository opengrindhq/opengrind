"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcde"


def long_chain(rng):
    return {
        "source": "a" * 1000,
        "target": "d" * 1000,
        "original": ["a", "b", "c"],
        "changed": ["b", "c", "d"],
        "cost": [1_000_000, 1_000_000, 1_000_000],
    }


def random_big(rng):
    source = "".join(LETTERS[rng.int(0, 4)] for _ in range(1000))
    target = "".join(LETTERS[rng.int(0, 4)] for _ in range(1000))
    original, changed, cost = [], [], []
    for _ in range(100):
        a = rng.int(0, 4)
        b = (a + rng.int(1, 4)) % 5
        original.append(LETTERS[a])
        changed.append(LETTERS[b])
        cost.append(rng.int(1, 1_000_000))
    return {"source": source, "target": target, "original": original, "changed": changed, "cost": cost}


def random_medium(rng):
    letters = "abcd"
    source = "".join(letters[rng.int(0, 3)] for _ in range(25))
    target = "".join(letters[rng.int(0, 3)] for _ in range(25))
    original, changed, cost = [], [], []
    for _ in range(8):
        size = rng.int(1, 2)
        a = "".join(letters[rng.int(0, 3)] for _ in range(size))
        b = "".join(letters[rng.int(0, 3)] for _ in range(size))
        if a != b:
            original.append(a)
            changed.append(b)
            cost.append(rng.int(1, 100))
    return {"source": source, "target": target, "original": original, "changed": changed, "cost": cost}
