def candies_left(n: int, k: int) -> int:
    # Wrong on purpose: asking for every candy is treated as invalid.
    if k >= n:
        return -1
    return n - k
