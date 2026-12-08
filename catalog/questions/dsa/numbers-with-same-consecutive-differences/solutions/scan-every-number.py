def nums_same_consec_diff(n: int, k: int) -> list[int]:
    found = []
    for value in range(10 ** (n - 1), 10 ** n):
        digits = str(value)
        if all(abs(int(a) - int(b)) == k for a, b in zip(digits, digits[1:])):
            found.append(value)
    return found
