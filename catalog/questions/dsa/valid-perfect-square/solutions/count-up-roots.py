def is_perfect_square(num: int) -> bool:
    i = 1
    square = i * i
    while square <= num:  # past num, every later square is bigger still
        if square == num:
            return True
        i += 1
        square = i * i
    return False
