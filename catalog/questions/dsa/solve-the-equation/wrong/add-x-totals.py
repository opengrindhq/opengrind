import re


def solve_equation(equation: str) -> str:
    left, right = equation.split("=")
    left_x, left_plain = _read_side(left)
    right_x, right_plain = _read_side(right)
    # Wrong on purpose: the right side's x total is added, as if its terms never crossed the equals sign.
    x_coef = left_x + right_x
    plain = right_plain - left_plain
    if x_coef == 0:
        return "Infinite solutions" if plain == 0 else "No solution"
    return f"x={plain // x_coef}"


def _read_side(side: str) -> tuple[int, int]:
    x_total, plain_total = 0, 0
    for term in re.findall(r"[+-]?[^+-]+", side):
        if term.endswith("x"):
            digits = term[:-1]
            if digits in ("", "+"):
                x_total += 1
            elif digits == "-":
                x_total -= 1
            else:
                x_total += int(digits)
        else:
            plain_total += int(term)
    return x_total, plain_total
