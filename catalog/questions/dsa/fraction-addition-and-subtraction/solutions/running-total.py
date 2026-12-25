from math import gcd
import re


def fraction_addition(expression: str) -> str:
    total_top, total_bottom = 0, 1
    for sign, top, bottom in re.findall(r"([+-]?)(\d+)/(\d+)", expression):
        n = int(top) * (-1 if sign == "-" else 1)
        d = int(bottom)
        # The sum over one shared bottom, before it is reduced.
        sum_top = total_top * d + n * total_bottom
        sum_bottom = total_bottom * d
        g = gcd(abs(sum_top), sum_bottom)
        total_top = sum_top // g
        total_bottom = sum_bottom // g
    return f"{total_top}/{total_bottom}"
