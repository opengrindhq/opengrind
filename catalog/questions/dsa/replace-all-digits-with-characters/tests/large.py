"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

PAIRS = 50  # 50 letter-digit pairs make exactly 100 characters, the limit


def random_text(rng):
    out = []
    for _ in range(PAIRS):
        letter = rng.int(0, 25)
        digit = rng.int(0, min(9, 25 - letter))
        out.append(chr(97 + letter))
        out.append(str(digit))
    return {"s": "".join(out)}


def ends_at_z(rng):
    # Each letter is chosen so its digit takes it exactly to 'z', the largest letter allowed.
    out = []
    for _ in range(PAIRS):
        digit = rng.int(0, 9)
        out.append(chr(97 + 25 - digit))
        out.append(str(digit))
    return {"s": "".join(out)}


def same_nine(rng):
    # Every digit is a 9, so each one must take its shift from its own letter.
    out = []
    for _ in range(PAIRS):
        out.append(chr(97 + rng.int(0, 16)))
        out.append("9")
    return {"s": "".join(out)}
