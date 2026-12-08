def is_palindrome(x: int) -> bool:
    # Wrong on purpose: forgets that an odd number of digits has a middle digit to skip.
    if x < 0 or (x % 10 == 0 and x != 0):
        return False
    half = 0
    while x > half:
        half = half * 10 + x % 10
        x //= 10
    return x == half
