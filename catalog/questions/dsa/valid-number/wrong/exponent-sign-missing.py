import re


def is_number(s):
    # The exponent is written without a sign, so a negative exponent is refused.
    return re.fullmatch(r"[+-]?(\d+\.?\d*|\.\d+)([eE]\d+)?", s) is not None
