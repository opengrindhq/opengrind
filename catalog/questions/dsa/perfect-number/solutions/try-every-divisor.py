def check_perfect_number(num: int) -> bool:
    total = 0
    for d in range(1, num):
        if num % d == 0:
            total += d
    return total == num
