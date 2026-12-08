def count_digit_one(n: int) -> int:
    return sum(str(i).count("1") for i in range(n + 1))
