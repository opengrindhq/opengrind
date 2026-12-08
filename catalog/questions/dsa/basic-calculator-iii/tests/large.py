"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 10_000


def long_sum(rng):
    # Single digits joined by random plus and minus signs: about 10,000 characters, every value small.
    parts = [str(rng.int(0, 9))]
    for _ in range((LENGTH - 1) // 2):
        parts.append("+" if rng.int(0, 1) == 0 else "-")
        parts.append(str(rng.int(0, 9)))
    return {"s": "".join(parts)}


def deep_nest(rng):
    # Brackets nested about 5,000 deep around a single digit.
    depth = (LENGTH - 1) // 2
    return {"s": "(" * depth + "7" + ")" * depth}
