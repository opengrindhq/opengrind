def add_binary(a: str, b: str) -> str:
    # Wrong on purpose: the carry out of the leftmost column is thrown away.
    i, j, carry = len(a) - 1, len(b) - 1, 0
    digits = []
    while i >= 0 or j >= 0:
        total = carry
        if i >= 0:
            total += int(a[i])
            i -= 1
        if j >= 0:
            total += int(b[j])
            j -= 1
        digits.append(str(total % 2))
        carry = total // 2
    return "".join(reversed(digits))
