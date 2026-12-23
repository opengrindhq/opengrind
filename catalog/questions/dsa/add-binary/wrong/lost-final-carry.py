def add_binary(a: str, b: str) -> str:
    # Wrong on purpose: the carry out of the leftmost column is thrown away.
    i, j, carry = len(a) - 1, len(b) - 1, 0
    digits = []
    while i >= 0 or j >= 0:
        x = y = 0
        if i >= 0:
            x = int(a[i])
            i -= 1
        if j >= 0:
            y = int(b[j])
            j -= 1
        total = x + y + carry
        digit, carry = total % 2, total // 2
        digits.append(str(digit))
    return "".join(reversed(digits))
