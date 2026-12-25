from math import gcd
import re


def fraction_addition(expression: str) -> str:
    # Wrong on purpose: reads every fraction as positive, so every minus sign is lost.
    total_top, total_bottom = 0, 1
    for top, bottom in re.findall(r"(\d+)/(\d+)", expression):
        n, d = int(top), int(bottom)
        sum_top = total_top * d + n * total_bottom
        sum_bottom = total_bottom * d
        g = gcd(sum_top, sum_bottom)
        total_top = sum_top // g
        total_bottom = sum_bottom // g
    return f"{total_top}/{total_bottom}"
