def add_strings(num1: str, num2: str) -> str:
    # Wrong on purpose: the carry left after the leftmost column is never written out.
    i, j, carry = len(num1) - 1, len(num2) - 1, 0
    digits = []
    while i >= 0 or j >= 0:
        x = ord(num1[i]) - ord("0") if i >= 0 else 0
        y = ord(num2[j]) - ord("0") if j >= 0 else 0
        total = x + y + carry
        digit, carry = total % 10, total // 10
        digits.append(chr(ord("0") + digit))
        i -= 1
        j -= 1
    return "".join(reversed(digits))
