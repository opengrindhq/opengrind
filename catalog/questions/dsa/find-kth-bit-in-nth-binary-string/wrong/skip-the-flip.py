def find_kth_bit(n: int, k: int) -> str:
    # Wrong on purpose: move to the partner in the left half, but never flip the bit.
    while n > 1:
        middle = 1 << (n - 1)
        if k == middle:
            return "1"
        if k > middle:
            k = (1 << n) - k
        n -= 1
    return "0"
