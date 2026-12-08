def min_changes(n: int, k: int) -> int:
    # Wrong on purpose: counts every bit where n and k differ, and never checks the direction.
    return bin(n ^ k).count("1")
