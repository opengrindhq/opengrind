def min_changes(n: int, k: int) -> int:
    # Every 1 bit of k must already be a 1 bit of n, since a change can only turn a bit off.
    if (n & k) != k:
        return -1
    return bin(n ^ k).count("1")
