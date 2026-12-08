def add_strings(num1: str, num2: str) -> str:
    # Wrong on purpose: the loop runs only over the digits of num1, so the leading digits of a longer num2 are lost.
    i, j, carry = len(num1) - 1, len(num2) - 1, 0
    out = []
    while i >= 0:
        total = ord(num1[i]) - ord("0") + (ord(num2[j]) - ord("0") if j >= 0 else 0) + carry
        out.append(chr(ord("0") + total % 10))
        carry = total // 10
        i -= 1
        j -= 1
    if carry:
        out.append("1")
    return "".join(reversed(out))
