"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2**63 - 1
K_MAX = 10**9


def random_tape(rng):
    # Build a 100-character string whose tape stays within the limit, and pick k inside the tape.
    pieces, size = ["a"], 1
    while len(pieces) < 100:
        if rng.int(0, 3) == 0:
            d = rng.int(2, 9)
            if size * d <= LIMIT - 200:
                pieces.append(str(d))
                size *= d
                continue
        pieces.append(chr(97 + rng.int(0, 25)))
        size += 1
    return {"s": "".join(pieces), "k": rng.int(1, min(size, K_MAX))}


def tall_tape(rng):
    # The tape repeats "xy" about 9 to the power of 16 times, so k = 10^9 lands deep inside it.
    return {"s": "xy" + "9" * 16 + "zw", "k": K_MAX}
