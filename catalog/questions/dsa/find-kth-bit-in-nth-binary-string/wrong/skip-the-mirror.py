def find_kth_bit(n: int, k: int) -> str:
    # Wrong on purpose: read the right half in order, not backwards.
    flipped = False
    while n > 1:
        middle = 1 << (n - 1)
        if k == middle:
            return "0" if flipped else "1"
        if k > middle:
            k = k - middle
            flipped = not flipped
        n -= 1
    return "1" if flipped else "0"
