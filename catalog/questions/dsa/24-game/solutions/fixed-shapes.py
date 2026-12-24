from fractions import Fraction
from itertools import permutations, product


def judge_point24(cards):
    for order in permutations(cards):
        w, x, y, z = (Fraction(card) for card in order)
        for op1, op2, op3 in product("+-*/", repeat=3):
            # The five ways to bracket four numbers, in order.
            shapes = (
                lambda: apply(apply(apply(w, op1, x), op2, y), op3, z),
                lambda: apply(apply(w, op1, apply(x, op2, y)), op3, z),
                lambda: apply(apply(w, op1, x), op2, apply(y, op3, z)),
                lambda: apply(w, op1, apply(apply(x, op2, y), op3, z)),
                lambda: apply(w, op1, apply(x, op2, apply(y, op3, z))),
            )
            for shape in shapes:
                try:
                    value = shape()
                except ZeroDivisionError:
                    continue
                if value == 24:
                    return True
    return False


def apply(left, op, right):
    if op == "+":
        return left + right
    if op == "-":
        return left - right
    if op == "*":
        return left * right
    return left / right
