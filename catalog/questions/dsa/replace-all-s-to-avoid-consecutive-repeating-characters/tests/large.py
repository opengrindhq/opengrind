"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_marks(rng):
    # The longest allowed string, with nothing but question marks.
    return {"s": "?" * 100}


def random_marks(rng):
    # Random letters and marks. A letter is never placed right after the same letter.
    out = []
    for _ in range(100):
        if rng.int(0, 2) == 0:
            out.append("?")
            continue
        prev = out[-1] if out else ""
        c = chr(97 + rng.int(0, 25))
        while c == prev:
            c = chr(97 + rng.int(0, 25))
        out.append(c)
    return {"s": "".join(out)}


def alternating_marks(rng):
    # Every mark sits between two a's, so it can be any letter except a.
    return {"s": "a?" * 50}
