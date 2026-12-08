def is_binary_palindrome(n: int) -> bool:
    # Wrong on purpose: reverses 64 bits, so the leading zeros end up in the wrong place.
    reversed_value = 0
    rest = n
    for _ in range(64):
        reversed_value = reversed_value * 2 + rest % 2
        rest //= 2
    return reversed_value == n
