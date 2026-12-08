def is_palindrome(x: int) -> bool:
    # Wrong on purpose: leaves out the rule that a number ending in zero is never a palindrome.
    if x < 0:
        return False
    half = 0
    while x > half:
        half = half * 10 + x % 10
        x //= 10
    return x == half or x == half // 10
