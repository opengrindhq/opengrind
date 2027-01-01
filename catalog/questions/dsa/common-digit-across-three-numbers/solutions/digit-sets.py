def common_digit(a: int, b: int, c: int) -> int:
    shared = set(range(10))  # before reading anything, any digit could be the one
    for number in (a, b, c):
        digits = {int(ch) for ch in str(number)}
        shared = shared & digits  # drop every digit this number lacks
    if not shared:
        return -1
    return shared.pop()
