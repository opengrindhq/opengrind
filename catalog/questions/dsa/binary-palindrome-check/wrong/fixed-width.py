def is_binary_palindrome(n: int) -> bool:
    # Wrong on purpose: always makes 64 passes, so the leading zeros of n are moved too.
    backwards = 0
    rest = n
    for _ in range(64):
        backwards = backwards * 2 + rest % 2
        rest //= 2
    return backwards == n
