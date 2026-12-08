"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def all_pluses(rng):
    return {"current_state": "+" * 60}


def random_board(rng):
    return {"current_state": "".join("+" if rng.int(0, 1) == 0 else "-" for _ in range(60))}


def broken_blocks(rng):
    out = []
    while len(out) < 60:
        block = rng.int(1, 9)
        out.extend("+" * block)
        out.append("-")
    return {"current_state": "".join(out[:60])}
