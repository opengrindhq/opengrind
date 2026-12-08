"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_record(rng):
    # About a thousand valid operations. Scores stay within 30,000 in size, so every total fits in 32 bits.
    ops = []
    scores = []
    while len(ops) < 1000:
        choice = rng.int(0, 9)
        if choice == 0 and scores:
            ops.append("C")
            scores.pop()
        elif choice == 1 and scores and abs(2 * scores[-1]) <= 30_000:
            ops.append("D")
            scores.append(2 * scores[-1])
        elif choice == 2 and len(scores) >= 2 and abs(scores[-1] + scores[-2]) <= 30_000:
            ops.append("+")
            scores.append(scores[-1] + scores[-2])
        else:
            value = rng.int(-30_000, 30_000)
            ops.append(str(value))
            scores.append(value)
    return {"operations": ops}


def cancel_heavy(rng):
    # Score, cancel, score, cancel: the record is empty at the end and the total is 0.
    return {"operations": ["30000", "C"] * 500}


def max_total(rng):
    # A thousand maximum scores: the largest total the limits allow, 30,000,000.
    return {"operations": ["30000"] * 1000}
