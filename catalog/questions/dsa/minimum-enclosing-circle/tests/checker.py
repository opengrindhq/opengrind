import math


def check(args, expected, actual):
    try:
        cx = float(actual[0])
        cy = float(actual[1])
        r = float(actual[2])
    except (TypeError, ValueError, IndexError):
        return False
    tol = 1e-5
    for x, y in zip(args["xs"], args["ys"]):
        if math.hypot(x - cx, y - cy) > r * (1 + tol) + 1e-7:
            return False
    if isinstance(expected, (list, tuple)) and len(expected) == 3:
        er = float(expected[2])
        if abs(r - er) > tol * max(1.0, er):
            return False
    return True
