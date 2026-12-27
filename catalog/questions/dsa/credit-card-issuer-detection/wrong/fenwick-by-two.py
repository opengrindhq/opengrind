def first_digits(digits: str, count: int) -> int:
    return int(digits[:count])


def find_issuer(digits: str) -> str:
    # Wrong on purpose: Fenwick is tested on two digits, so a number too short for its range still matches.
    one = first_digits(digits, 1)
    if one == 4:
        return "Lynx"
    if len(digits) >= 2:
        two = first_digits(digits, 2)
        if two == 34 or two == 37:
            return "Orca"
        if 51 <= two <= 55:
            return "Heron"
    if len(digits) >= 3:
        three = first_digits(digits, 3)
        if 300 <= three <= 305:
            return "Quill"
    if digits.startswith("60"):
        return "Fenwick"
    return "Unknown"
