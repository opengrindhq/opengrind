def check_valid_string(s: str) -> bool:
    low = high = 0  # the fewest and the most open brackets this prefix can leave
    for ch in s:
        if ch == "(":
            low, high = low + 1, high + 1
        elif ch == ")":
            low, high = low - 1, high - 1
        else:
            low, high = low - 1, high + 1
        if high < 0:
            return False
        low = max(low, 0)
    return low == 0
