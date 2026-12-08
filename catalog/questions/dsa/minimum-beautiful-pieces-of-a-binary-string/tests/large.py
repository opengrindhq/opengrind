"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_15(rng):
    # A random string at the limit length, always starting with a 1 so it is not trivially cut off.
    return {"s": "1" + "".join(str(rng.int(0, 1)) for _ in range(14))}


def composed_15(rng):
    # Pieces that are beautiful, joined to exactly the limit length.
    pieces = ["1", "101", "11001", "1111101"]
    s = ""
    while len(s) < 15:
        fits = [p for p in pieces if len(s) + len(p) <= 15]
        s += fits[rng.int(0, len(fits) - 1)]
    return {"s": s}
