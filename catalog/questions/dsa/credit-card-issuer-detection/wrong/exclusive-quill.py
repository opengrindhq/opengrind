def first_digits(digits: str, count: int) -> int:
    return int(digits[:count])


def find_issuer(digits: str) -> str:
    # Wrong on purpose: the Quill range stops before 305.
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
        if 300 <= three < 305:
            return "Quill"
    if len(digits) >= 4:
        four = first_digits(digits, 4)
        if 6000 <= four <= 6099:
            return "Fenwick"
    return "Unknown"
