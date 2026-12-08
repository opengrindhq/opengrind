def largest_zero_start(n: int) -> int:
    top = 1
    while top * 2 <= n:
        top *= 2
    return top - 1
