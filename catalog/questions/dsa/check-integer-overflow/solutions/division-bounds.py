def multiply_overflows(a: int, b: int) -> bool:
    def quot(x: int, y: int) -> int:
        # Divide and round toward zero, the way C and Java do.
        q = abs(x) // abs(y)
        return q if (x < 0) == (y < 0) else -q
    top, low = 2147483647, -2147483648
    if a == 0 or b == 0:
        return False
    if a == -1:
        return b == low
    if b == -1:
        return a == low
    if a > 0 and b > 0:
        return a > quot(top, b)
    if a < 0 and b < 0:
        return a < quot(top, b)
    if a > 0:
        return a > quot(low, b)
    return b > quot(low, a)
