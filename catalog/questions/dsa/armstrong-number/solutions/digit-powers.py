def is_armstrong(num: int) -> bool:
    digits = str(num)
    k = len(digits)
    total = sum(int(d) ** k for d in digits)
    return total == num
