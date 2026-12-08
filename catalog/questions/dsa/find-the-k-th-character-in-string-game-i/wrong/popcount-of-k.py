def kth_character(k: int) -> str:
    # Wrong on purpose: counts the bits of k, not of the zero-based position k - 1.
    return chr(ord("a") + bin(k).count("1") % 26)
