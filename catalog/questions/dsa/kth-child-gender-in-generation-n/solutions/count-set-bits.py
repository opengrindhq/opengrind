def kth_child_gender(n: int, k: int) -> bool:
    # The parent of index i is i // 2. An odd index, one whose last bit is 1, is a
    # second child, whose flag is a flip of its parent's. Halving drops that bit,
    # so the flips on the way up to the root are the 1 bits of the index.
    index = k - 1
    flips = bin(index).count("1")
    return flips % 2 == 0
