def has_alternating_bits(n: int) -> bool:
    # Wrong on purpose: only checks that no two one bits touch, so runs of zeros slip through.
    return (n & (n >> 1)) == 0
