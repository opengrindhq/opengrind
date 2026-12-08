def add_strings(a: str, b: str) -> str:
    i, j, carry = len(a) - 1, len(b) - 1, 0
    out = []
    while i >= 0 or j >= 0 or carry:
        x = ord(a[i]) - 48 if i >= 0 else 0
        y = ord(b[j]) - 48 if j >= 0 else 0
        carry, digit = divmod(x + y + carry, 10)
        out.append(chr(digit + 48))
        i -= 1
        j -= 1
    return "".join(reversed(out))


def multiply(num1: str, num2: str) -> str:
    total = "0"
    for place, digit in enumerate(reversed(num2)):
        partial = "0"
        for _ in range(int(digit)):
            partial = add_strings(partial, num1)
        total = add_strings(total, partial + "0" * place)
    return total.lstrip("0") or "0"
