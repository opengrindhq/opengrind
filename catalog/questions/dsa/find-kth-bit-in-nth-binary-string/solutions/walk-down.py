def find_kth_bit(n: int, k: int) -> str:
    flipped = False
    while n > 1:
        middle = 1 << (n - 1)
        if k == middle:
            return "0" if flipped else "1"
        if k > middle:
            # The right half is the left half read backwards, with every bit changed.
            k = (1 << n) - k
            flipped = not flipped
        n -= 1
    return "1" if flipped else "0"
