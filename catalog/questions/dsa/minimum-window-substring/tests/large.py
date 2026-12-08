"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_text(rng):
    # Random mixed-case letters from a small set, with a random-looking t of a thousand letters.
    letters = "aAbBcC"
    s = "".join(letters[rng.int(0, 5)] for _ in range(100000))
    t = "".join(letters[rng.int(0, 5)] for _ in range(1000))
    return {"s": s, "t": t}


def rare_letter(rng):
    # Only one q at the end of s, and t needs two, so no piece works.
    s = "".join("xyz"[rng.int(0, 2)] for _ in range(99999)) + "q"
    return {"s": s, "t": "qq"}


def long_run(rng):
    # One long run of a, then a single b at the very end. The only good piece is the last two letters.
    return {"s": "a" * 99999 + "b", "t": "ab"}
