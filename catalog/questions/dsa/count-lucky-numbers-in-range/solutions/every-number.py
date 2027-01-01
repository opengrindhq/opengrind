import math

def count_lucky_numbers(l: int, r: int) -> int:
    count = 0
    for x in range(l, r + 1):
        root = math.isqrt(x)
        remainder = x % root
        if remainder == 0:
            count += 1
    return count
