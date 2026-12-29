def count_substrings(s: str, c: str) -> int:
    k = 0
    for ch in s:
        if ch == c:
            k += 1
    # A substring is picked by its first and last copy of c, and those two may be the same copy.
    return k * (k + 1) // 2
