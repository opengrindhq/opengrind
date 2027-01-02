def kth_digit(n: int, m: int, k: int) -> int:
    power = 1
    for _ in range(m):
        power *= n
    unit = 1
    for _ in range(k - 1):
        unit *= 10
    kept = power // unit
    digit = kept % 10
    return digit
