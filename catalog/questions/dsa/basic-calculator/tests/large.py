"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_expression(rng):
    # Pieces joined by plus or minus. Each piece is a digit, a bracketed digit, a bracketed negative digit,
    # or a bracketed sum, so no two operators ever sit together.
    pieces = []
    for i in range(45_000):
        if i:
            pieces.append("+-"[rng.int(0, 1)])
        kind = rng.int(0, 3)
        digit = str(rng.int(0, 9))
        if kind == 0:
            pieces.append(digit)
        elif kind == 1:
            pieces.append("(" + digit + ")")
        elif kind == 2:
            pieces.append("(-" + digit + ")")
        else:
            pieces.append("(" + digit + "+" + str(rng.int(0, 9)) + ")")
    return {"s": "".join(pieces)}


def long_chain(rng):
    # 150,000 single digits joined by plus and minus, alternating: 299,999 characters.
    pieces = []
    for i in range(150_000):
        if i:
            pieces.append("+-"[i % 2])
        pieces.append(str(rng.int(0, 9)))
    return {"s": "".join(pieces)}


def deep_minus_groups(rng):
    # Every group sits inside the one before it, each opened by a minus: -(-(-( ... 1 ... ))).
    depth = rng.int(60_000, 70_000)
    return {"s": "-(" * depth + "1" + ")" * depth}
