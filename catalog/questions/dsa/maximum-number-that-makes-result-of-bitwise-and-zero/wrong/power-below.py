def largest_zero_start(n: int) -> int:
    # Wrong on purpose: uses the largest power of two strictly below n.
    top = 1
    while top * 2 < n:
        top *= 2
    return top - 1
