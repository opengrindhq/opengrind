def count_digits(num: int) -> int:
    digits = set(str(num))
    return sum(1 for ch in digits if num % int(ch) == 0)
