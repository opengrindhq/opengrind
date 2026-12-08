import re


def fraction_addition(expression: str) -> str:
    # Wrong on purpose: adds the fractions correctly but never reduces the total.
    total_num, total_den = 0, 1
    for sign, num, den in re.findall(r"([+-]?)(\d+)/(\d+)", expression):
        n = int(num) * (-1 if sign == "-" else 1)
        d = int(den)
        total_num = total_num * d + n * total_den
        total_den *= d
    return f"{total_num}/{total_den}"
