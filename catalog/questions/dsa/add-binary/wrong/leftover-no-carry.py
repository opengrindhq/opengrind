def add_binary(a: str, b: str) -> str:
    # Wrong on purpose: once the shorter string ends, writes a waiting carry as its own digit and copies the rest of the longer one.
    i, j, carry = len(a) - 1, len(b) - 1, 0
    digits = []
    while i >= 0 and j >= 0:
        total = carry + int(a[i]) + int(b[j])
        digits.append(str(total % 2))
        carry = total // 2
        i -= 1
        j -= 1
    if carry:
        digits.append("1")
    rest = a[: i + 1] if i >= 0 else b[: j + 1]
    return rest + "".join(reversed(digits))
