def count_substrings(s: str, c: str) -> int:
    # A substring is picked by its first and last copy of c, and those two may be the same copy.
    k = s.count(c)
    return k * (k + 1) // 2
