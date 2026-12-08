from math import gcd
import re


def fraction_addition(expression: str) -> str:
    # Wrong on purpose: reads every fraction as positive, so a minus sign is lost.
    total_num, total_den = 0, 1
    for num, den in re.findall(r"(\d+)/(\d+)", expression):
        n, d = int(num), int(den)
        total_num = total_num * d + n * total_den
        total_den *= d
        g = gcd(total_num, total_den)
        total_num //= g
        total_den //= g
    return f"{total_num}/{total_den}"
