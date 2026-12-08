from fractions import Fraction
from itertools import permutations, product


def judge_point24(cards):
    # Wrong on purpose: combines the cards strictly left to right, so no pair is ever grouped first.
    for order in permutations(cards):
        for ops in product("+-*/", repeat=3):
            value = Fraction(order[0])
            try:
                for op, card in zip(ops, order[1:]):
                    value = apply(value, op, Fraction(card))
            except ZeroDivisionError:
                continue
            if value == 24:
                return True
    return False


def apply(x, op, y):
    if op == "+":
        return x + y
    if op == "-":
        return x - y
    if op == "*":
        return x * y
    return x / y
