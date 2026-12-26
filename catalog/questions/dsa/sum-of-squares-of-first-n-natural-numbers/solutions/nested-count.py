def sum_of_squares(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        for count in range(i):
            total += i
    return total
