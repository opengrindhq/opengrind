def find_kth_bit(n: int, k: int) -> str:
    # Wrong on purpose: follow the mirror position into the left half, but never change the bit.
    while n > 1:
        middle = 1 << (n - 1)
        if k == middle:
            return "1"
        if k > middle:
            k = (1 << n) - k
        n -= 1
    return "0"
