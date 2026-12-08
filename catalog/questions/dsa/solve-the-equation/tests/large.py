"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Each equation is built around a whole-number answer, so it always has exactly one solution."""

PER_SIDE = 100


def _term(value, is_x):
    if is_x:
        if value == 1:
            return "x"
        if value == -1:
            return "-x"
        return f"{value}x"
    return str(value)


def _join(texts):
    out = []
    for text in texts:
        if out and not text.startswith("-"):
            out.append("+")
        out.append(text)
    return "".join(out)


def _equation(rng, x_tenths, answer_scale):
    left = [(rng.int(-9, 9), rng.int(1, 10) <= x_tenths) for _ in range(PER_SIDE)]
    right = [(rng.int(-9, 9), rng.int(1, 10) <= x_tenths) for _ in range(PER_SIDE)]
    left_x = sum(v for v, is_x in left if is_x)
    right_x = sum(v for v, is_x in right if is_x)
    if left_x == right_x:
        left.append((1, True))
        left_x += 1
    coef = left_x - right_x
    left_plain = sum(v for v, is_x in left if not is_x)
    right_plain = sum(v for v, is_x in right if not is_x)
    # Pad the right side with plain numbers until its plain difference is coef times a whole number.
    delta = coef * rng.int(-answer_scale, answer_scale) - (right_plain - left_plain)
    while delta != 0:
        step = max(-100, min(100, delta))
        right.append((step, False))
        delta -= step
    left_text = _join([_term(v, is_x) for v, is_x in left])
    right_text = _join([_term(v, is_x) for v, is_x in right])
    return {"equation": left_text + "=" + right_text}


def mixed_terms(rng):
    return _equation(rng, 5, 3)


def x_heavy(rng):
    return _equation(rng, 9, 3)


def plain_heavy(rng):
    return _equation(rng, 1, 3)
