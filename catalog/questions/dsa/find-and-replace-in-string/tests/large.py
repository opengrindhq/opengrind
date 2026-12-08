"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def scattered_edits(rng):
    # 100 edits, each inside its own stretch of ten positions, so no two replaced stretches overlap.
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = "".join(letters[rng.int(0, 25)] for _ in range(1000))
    indices, sources, targets = [], [], []
    for j in range(100):
        i = j * 10 + rng.int(0, 3)
        length = rng.int(1, 6)
        indices.append(i)
        sources.append(s[i:i + length])
        targets.append("".join(letters[rng.int(0, 25)] for _ in range(rng.int(1, 50))))
    order = list(range(100))
    rng.shuffle(order)
    return {
        "s": s,
        "indices": [indices[o] for o in order],
        "sources": [sources[o] for o in order],
        "targets": [targets[o] for o in order],
    }


def full_length_edits(rng):
    # The string is at its longest and twenty edits each replace a source of the longest allowed length.
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = "".join(letters[rng.int(0, 25)] for _ in range(1000))
    indices = [j * 50 for j in range(20)]
    sources = [s[i:i + 50] for i in indices]
    targets = ["".join(letters[rng.int(0, 25)] for _ in range(50)) for _ in indices]
    return {"s": s, "indices": indices, "sources": sources, "targets": targets}


def all_miss(rng):
    # The string uses only a, b and c, and every source uses x, y and z, so no edit applies.
    s = "".join("abc"[rng.int(0, 2)] for _ in range(1000))
    indices = [rng.int(0, 999) for _ in range(100)]
    sources = ["".join("xyz"[rng.int(0, 2)] for _ in range(rng.int(1, 4))) for _ in range(100)]
    targets = ["".join("abc"[rng.int(0, 2)] for _ in range(rng.int(1, 50))) for _ in range(100)]
    return {"s": s, "indices": indices, "sources": sources, "targets": targets}
