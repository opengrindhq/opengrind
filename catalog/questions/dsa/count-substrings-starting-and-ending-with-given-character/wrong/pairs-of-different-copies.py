def count_substrings(s: str, c: str) -> int:
    # Wrong on purpose: needs two different copies of c, so a lone copy never counts.
    k = s.count(c)
    return k * (k - 1) // 2
