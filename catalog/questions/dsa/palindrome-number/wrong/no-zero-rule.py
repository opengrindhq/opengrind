def is_palindrome(x: int) -> bool:
    # Wrong on purpose: leaves out the rule that a number ending in zero is never a palindrome.
    if x < 0:
        return False
    half = 0
    while x > half:
        digit = x % 10
        half = half * 10 + digit
        x //= 10
    trimmed = half // 10
    return x == half or x == trimmed
