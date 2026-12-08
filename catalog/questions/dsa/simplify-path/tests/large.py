"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 3000
PIECES = ["a", "bc", "_", "7", "..", ".", "...", "x_y", "Docs"]


def large_random(rng):
    out = ["/"]
    used = 1
    while True:
        piece = PIECES[rng.int(0, len(PIECES) - 1)]
        chunk = piece + "/" * rng.int(1, 2)
        if used + len(chunk) > LIMIT:
            break
        out.append(chunk)
        used += len(chunk)
    return {"path": "".join(out)}


def large_climb(rng):
    # A thousand names, then three hundred and thirty-three climbs: the names that survive are the first 667.
    return {"path": "".join(["/a"] * 1000 + ["/.."] * 333)}
