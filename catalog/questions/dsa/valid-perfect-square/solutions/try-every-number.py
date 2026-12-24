def is_perfect_square(num: int) -> bool:
    for i in range(1, num + 1):
        square = i * i
        if square == num:
            return True
    return False
