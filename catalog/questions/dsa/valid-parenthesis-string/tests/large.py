"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_line(rng):
    return {"s": "".join("()*"[rng.int(0, 2)] for _ in range(N))}


def valid_with_stars(rng):
    # Build a balanced string first, then turn about 40 percent of its symbols into stars. A star can
    # take the role of the bracket it replaced, so the result is still balanced.
    half = N // 2
    chars = []
    opens = 0
    depth = 0
    for _ in range(N):
        if opens < half and (depth == 0 or rng.int(0, 2) > 0):
            chars.append("(")
            opens += 1
            depth += 1
        else:
            chars.append(")")
            depth -= 1
    return {"s": "".join("*" if rng.int(0, 99) < 40 else c for c in chars)}


def open_heavy(rng):
    # Two more open brackets than the stars can close.
    return {"s": "(" * 51 + "*" * 49}
