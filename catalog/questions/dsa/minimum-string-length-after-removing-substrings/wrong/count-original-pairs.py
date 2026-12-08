def min_length(s: str) -> int:
    # Wrong on purpose: counts the pairs in the original string only, so pairs that form after a removal are missed.
    pairs = s.count("AB") + s.count("CD")
    return len(s) - 2 * pairs
