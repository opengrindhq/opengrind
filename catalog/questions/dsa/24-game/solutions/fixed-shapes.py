from fractions import Fraction
from itertools import permutations, product


def judge_point24(cards):
    for order in permutations(cards):
        a, b, c, d = (Fraction(x) for x in order)
        for o1, o2, o3 in product("+-*/", repeat=3):
            # The five ways to bracket four numbers, in order.
            shapes = (
                lambda: apply(apply(apply(a, o1, b), o2, c), o3, d),
                lambda: apply(apply(a, o1, apply(b, o2, c)), o3, d),
                lambda: apply(apply(a, o1, b), o2, apply(c, o3, d)),
                lambda: apply(a, o1, apply(apply(b, o2, c), o3, d)),
                lambda: apply(a, o1, apply(b, o2, apply(c, o3, d))),
            )
            for shape in shapes:
                try:
                    if shape() == 24:
                        return True
                except ZeroDivisionError:
                    pass
    return False


def apply(x, op, y):
    if op == "+":
        return x + y
    if op == "-":
        return x - y
    if op == "*":
        return x * y
    return x / y
