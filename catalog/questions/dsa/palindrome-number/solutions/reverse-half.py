def is_palindrome(x: int) -> bool:
    if x < 0 or (x % 10 == 0 and x != 0):
        return False
    half = 0
    while x > half:
        digit = x % 10
        half = half * 10 + digit
        x //= 10
    trimmed = half // 10
    return x == half or x == trimmed
