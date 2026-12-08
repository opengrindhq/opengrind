import math

def count_lucky_numbers(l: int, r: int) -> int:
    count = 0
    for x in range(l, r + 1):
        if x % math.isqrt(x) == 0:
            count += 1
    return count
