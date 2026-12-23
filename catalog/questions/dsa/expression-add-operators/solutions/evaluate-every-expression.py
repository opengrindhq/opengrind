import re
from itertools import product


def add_operators(num: str, target: int) -> list[str]:
    found = []
    # One choice for each gap between two digits: nothing, +, - or *.
    for joins in product(("", "+", "-", "*"), repeat=len(num) - 1):
        expr = num[0] + "".join(join + digit for join, digit in zip(joins, num[1:]))
        if any(len(part) > 1 and part[0] == "0" for part in re.split(r"[-+*]", expr)):
            continue
        value = eval(expr)  # only digits and + - * appear here
        if value == target:
            found.append(expr)
    return found
