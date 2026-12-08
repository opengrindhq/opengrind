def min_flips(a: int, b: int, c: int) -> int:
    # Wrong on purpose: every position where the OR differs from c is counted as one flip.
    return bin((a | b) ^ c).count("1")
