def is_binary_palindrome(n: int) -> bool:
    # Wrong on purpose: only the first and last bits are compared.
    length = n.bit_length()
    return (n & 1) == ((n >> (length - 1)) & 1)
