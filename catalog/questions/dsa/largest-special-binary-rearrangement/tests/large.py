"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_special(rng):
    # A random walk that never goes below zero and ends at zero: every prefix has at least as many 1s as 0s.
    s = []
    balance = 0
    for step in range(N):
        remaining = N - step
        can_open = balance + 1 <= remaining - 1
        can_close = balance > 0
        if can_open and can_close:
            opening = rng.int(0, 1) == 1
        else:
            opening = can_open
        s.append("1" if opening else "0")
        balance += 1 if opening else -1
    return {"s": "".join(s)}


def deep_half(rng):
    return {"s": "1" * 25 + "0" * 25}


def repeated_pairs(rng):
    return {"s": "10" * 25}
