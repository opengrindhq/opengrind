def kth_grammar(n: int, k: int) -> int:
    # Wrong on purpose: flips on odd positions instead of even ones.
    flips = 0
    while n > 1:
        if k % 2 == 1:
            flips ^= 1
        k = (k + 1) // 2
        n -= 1
    return flips
