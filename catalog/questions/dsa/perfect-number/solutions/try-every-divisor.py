def check_perfect_number(num: int) -> bool:
    total = 0
    for d in range(1, num):
        remainder = num % d
        if remainder == 0:
            total += d
    return total == num
