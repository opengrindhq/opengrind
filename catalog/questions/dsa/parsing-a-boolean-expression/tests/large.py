"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

OPS = "&|!"


def deep_nots(rng):
    # 6,666 NOTs wrapped around one true: as deep as the length limit allows.
    return {"expression": "!(" * 6666 + "t" + ")" * 6666}


def _expr(rng, depth, budget):
    # budget[0] counts the operators still allowed, which keeps the whole string under the length limit.
    if depth >= 10 or budget[0] <= 0 or rng.int(0, 4) == 0:
        return "t" if rng.int(0, 1) else "f"
    budget[0] -= 1
    op = OPS[rng.int(0, 2)]
    if op == "!":
        return "!(" + _expr(rng, depth + 1, budget) + ")"
    parts = [_expr(rng, depth + 1, budget) for _ in range(rng.int(1, 4))]
    return op + "(" + ",".join(parts) + ")"


def random_expression(rng):
    return {"expression": _expr(rng, 0, [1500])}
