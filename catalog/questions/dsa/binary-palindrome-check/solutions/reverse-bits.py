def is_binary_palindrome(n: int) -> bool:
    rest = n
    backwards = 0
    while rest > 0:
        bit = rest % 2
        backwards = backwards * 2 + bit
        rest //= 2
    return backwards == n
