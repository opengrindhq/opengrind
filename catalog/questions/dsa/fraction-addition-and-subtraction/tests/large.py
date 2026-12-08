"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def ten_mixed(rng):
    # Ten fractions in lowest terms, each with a random sign after the first.
    text = ""
    for i in range(10):
        while True:
            n = rng.int(1, 10)
            d = rng.int(1, 10)
            a, b = n, d
            while b:
                a, b = b, a % b
            if a == 1:
                break
        sign = "-" if rng.int(0, 1) else "+"
        if i == 0:
            text += "-" if sign == "-" else ""
        else:
            text += sign
        text += f"{n}/{d}"
    return {"expression": text}


def ten_subtracted(rng):
    # The first fraction is added; the other nine are taken away.
    text = ""
    for i in range(10):
        while True:
            n = rng.int(1, 10)
            d = rng.int(1, 10)
            a, b = n, d
            while b:
                a, b = b, a % b
            if a == 1:
                break
        text += f"{n}/{d}" if i == 0 else f"-{n}/{d}"
    return {"expression": text}


def ten_added(rng):
    # Ten fractions in lowest terms, all added.
    text = ""
    for i in range(10):
        while True:
            n = rng.int(1, 10)
            d = rng.int(1, 10)
            a, b = n, d
            while b:
                a, b = b, a % b
            if a == 1:
                break
        text += f"{n}/{d}" if i == 0 else f"+{n}/{d}"
    return {"expression": text}
