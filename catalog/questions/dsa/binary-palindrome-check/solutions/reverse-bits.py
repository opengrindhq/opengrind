def is_binary_palindrome(n: int) -> bool:
    rest = n
    reversed_value = 0
    while rest > 0:
        reversed_value = reversed_value * 2 + rest % 2
        rest //= 2
    return reversed_value == n
