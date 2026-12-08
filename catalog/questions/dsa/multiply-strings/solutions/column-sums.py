def multiply(num1: str, num2: str) -> str:
    n, m = len(num1), len(num2)
    cells = [0] * (n + m)
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            # The two digits' places add up to a column; the column to the right holds the units.
            cells[i + j + 1] += (ord(num1[i]) - 48) * (ord(num2[j]) - 48)
    # Sweep right to left, carrying the tens of each column into the column on its left.
    for k in range(n + m - 1, 0, -1):
        cells[k - 1] += cells[k] // 10
        cells[k] %= 10
    digits = "".join(str(c) for c in cells).lstrip("0")
    return digits or "0"
