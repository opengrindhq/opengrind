def common_digit(a: int, b: int, c: int) -> int:
    kept = set(range(10))  # before reading anything, any digit could be the one
    for number in (a, b, c):
        digits = {int(ch) for ch in str(number)}
        kept = kept & digits  # drop every digit this number lacks
    answer = max(kept, default=-1)  # the one digit left, or -1 if none is
    return answer
