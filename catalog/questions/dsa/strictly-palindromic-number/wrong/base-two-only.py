def is_strictly_palindromic(n: int) -> bool:
    # Wrong on purpose: only base 2 is checked.
    bits = bin(n)[2:]
    return bits == bits[::-1]
