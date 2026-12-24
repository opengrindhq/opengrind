def add_digits(num: int) -> int:
    if num == 0:
        return 0
    column = (num - 1) % 9
    answer = 1 + column
    return answer
