def count_digit_one(n: int) -> int:
    total = 0
    for i in range(n + 1):
        ones = str(i).count("1")  # how many 1s are written in this number
        total += ones
    return total
