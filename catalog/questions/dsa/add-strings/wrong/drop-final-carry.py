def add_strings(num1: str, num2: str) -> str:
    # Wrong on purpose: the carry left after the leftmost column is never written out.
    i, j, carry = len(num1) - 1, len(num2) - 1, 0
    out = []
    while i >= 0 or j >= 0:
        a = ord(num1[i]) - ord("0") if i >= 0 else 0
        b = ord(num2[j]) - ord("0") if j >= 0 else 0
        total = a + b + carry
        out.append(chr(ord("0") + total % 10))
        carry = total // 10
        i -= 1
        j -= 1
    return "".join(reversed(out))
