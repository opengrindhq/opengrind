def sum_of_squares(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        for _ in range(i):
            total += i
    return total
