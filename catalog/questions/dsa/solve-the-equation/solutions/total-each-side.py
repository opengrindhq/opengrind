import re


def solve_equation(equation: str) -> str:
    left_side, right_side = equation.split("=")
    left_x, left_plain = read_side(left_side)
    right_x, right_plain = read_side(right_side)
    # Take the right side's x terms, then the left side's plain number, away from both sides.
    x_coef = left_x - right_x
    plain = right_plain - left_plain
    if x_coef == 0:
        return "Infinite solutions" if plain == 0 else "No solution"
    x = plain // x_coef
    return f"x={x}"


# Returns the x total and the plain total of one side, in that order.
def read_side(side: str) -> tuple[int, int]:
    x_total, plain_total = 0, 0
    # A term is an optional sign and everything up to the next sign.
    for term in re.findall(r"[+-]?[^+-]+", side):
        if term.endswith("x"):
            count = term[:-1]
            if count in ("", "+", "-"):  # a bare x is one x
                count += "1"
            value = int(count)
            x_total += value
        else:
            value = int(term)
            plain_total += value
    return x_total, plain_total
