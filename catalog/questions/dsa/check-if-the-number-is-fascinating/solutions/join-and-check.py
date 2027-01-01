def is_fascinating(n: int) -> bool:
    joined = ""
    for times in range(1, 4):
        multiple = times * n
        joined += str(multiple)
    if len(joined) != 9:
        return False
    seen = set()
    for digit in joined:
        if digit == "0" or digit in seen:
            return False
        seen.add(digit)
    return True
