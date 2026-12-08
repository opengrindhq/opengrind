"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_stars(rng):
    # Track how many letters are still standing so every star has one to cancel.
    out = []
    standing = 0
    for _ in range(N):
        if standing > 0 and rng.int(0, 2) == 0:
            out.append("*")
            standing -= 1
        else:
            out.append(chr(97 + rng.int(0, 25)))
            standing += 1
    return {"s": "".join(out)}


def letters_then_stars(rng):
    # A long run of letters, then stars that eat into it from the right.
    letters = "".join(chr(97 + rng.int(0, 25)) for _ in range(60_000))
    return {"s": letters + "*" * 40_000}


def repeated_pairs(rng):
    # Each "ab*" leaves one a standing, so the answer is a run of a's followed by c.
    return {"s": "ab*" * 33_333 + "c"}
