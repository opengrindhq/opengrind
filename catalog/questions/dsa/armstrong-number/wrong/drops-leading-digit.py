def is_armstrong(num: int) -> bool:
    # Wrong on purpose: the loop stops at one digit, so the leading digit is never added.
    original = num
    k = len(str(num))
    total = 0
    while num > 9:
        total += (num % 10) ** k
        num //= 10
    return total == original
