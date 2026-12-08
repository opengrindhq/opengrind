def is_perfect_square(num: int) -> bool:
    for i in range(1, num + 1):
        if i * i == num:
            return True
    return False
