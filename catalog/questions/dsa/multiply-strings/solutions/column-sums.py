def add_pairs(num1: str, num2: str, totals: list[int]) -> None:
    n, m = len(num1), len(num2)
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            a = ord(num1[i]) - 48
            b = ord(num2[j]) - 48
            product = a * b
            # The last digits, i = n - 1 and j = m - 1, land in the last column, n + m - 1.
            column = i + j + 1
            totals[column] += product


def multiply(num1: str, num2: str) -> str:
    columns = [0] * (len(num1) + len(num2))
    add_pairs(num1, num2, columns)
    # Sweep right to left, carrying the tens of each column into the column on its left.
    for k in range(len(columns) - 1, 0, -1):
        total = columns[k]
        carry = total // 10
        columns[k] = total % 10
        left = k - 1
        columns[left] += carry
    digits = "".join(str(c) for c in columns).lstrip("0")
    return digits or "0"
