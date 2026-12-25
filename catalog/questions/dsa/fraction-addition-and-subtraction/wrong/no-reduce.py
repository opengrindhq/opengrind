import re


def fraction_addition(expression: str) -> str:
    # Wrong on purpose: adds the fractions correctly but never reduces the total.
    total_top, total_bottom = 0, 1
    for sign, top, bottom in re.findall(r"([+-]?)(\d+)/(\d+)", expression):
        n = int(top) * (-1 if sign == "-" else 1)
        d = int(bottom)
        total_top = total_top * d + n * total_bottom
        total_bottom *= d
    return f"{total_top}/{total_bottom}"
