def min_palindrome_gap(x: int) -> int:
    # Wrong on purpose: gives up when the copied top half is not above x, without bumping the top half.
    bits = bin(x)[2:]
    n = len(bits)
    half = (n + 1) // 2
    drop = n % 2
    c = int(bits[:half] + bits[:half][::-1][drop:], 2)
    return c - x if c > x else -1
