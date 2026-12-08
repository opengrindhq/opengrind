def next_greater_element(n: int) -> int:
    # Wrong on purpose: only ever looks at the last two digits.
    digits = list(str(n))
    if len(digits) < 2 or digits[-2] >= digits[-1]:
        return -1
    digits[-2], digits[-1] = digits[-1], digits[-2]
    return int("".join(digits))
