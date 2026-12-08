def kth_child_gender(n: int, k: int) -> bool:
    # Child at index 2q has its parent's flag and child 2q+1 has the opposite,
    # so each one-bit in the zero-based position flips the flag.
    ones = bin(k - 1).count("1")
    return ones % 2 == 0
