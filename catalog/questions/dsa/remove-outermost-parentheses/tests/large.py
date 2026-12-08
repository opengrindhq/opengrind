"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walk(rng):
    # Each step opens or closes at random, but never closes at depth zero and always leaves
    # enough characters to close every bracket still open.
    out = []
    depth = 0
    for i in range(N):
        remaining = N - i
        if depth == 0:
            opens = True
        elif depth == remaining:
            opens = False
        else:
            opens = rng.int(0, 1) == 0
        if opens:
            out.append("(")
            depth += 1
        else:
            out.append(")")
            depth -= 1
    return {"s": "".join(out)}


def deep_nest(rng):
    # Half openings, then half closings: one block nested 50,000 levels deep.
    return {"s": "(" * (N // 2) + ")" * (N // 2)}


def many_blocks(rng):
    # Blocks are either a bare pair or a single nest, picked at random, until the string is full.
    parts = []
    total = 0
    while total + 2 <= N:
        block = "()" if rng.int(0, 1) == 0 else "(())"
        if total + len(block) > N:
            block = "()"
        parts.append(block)
        total += len(block)
    return {"s": "".join(parts)}
