def is_fascinating(n: int) -> bool:
    doubled = 2 * n
    tripled = 3 * n
    joined = str(n) + str(doubled) + str(tripled)
    if len(joined) != 9:
        return False
    seen = set()
    for digit in joined:
        if digit == "0" or digit in seen:
            return False
        seen.add(digit)
    return True
