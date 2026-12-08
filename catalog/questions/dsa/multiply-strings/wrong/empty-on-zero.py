def multiply(num1: str, num2: str) -> str:
    # Wrong on purpose: a product of zero is stripped down to an empty string.
    n, m = len(num1), len(num2)
    cells = [0] * (n + m)
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            cells[i + j + 1] += (ord(num1[i]) - 48) * (ord(num2[j]) - 48)
    for k in range(n + m - 1, 0, -1):
        cells[k - 1] += cells[k] // 10
        cells[k] %= 10
    return "".join(str(c) for c in cells).lstrip("0")
