def can_make_subsequence(str1: str, str2: str) -> bool:
    # Wrong on purpose: looks for a plain subsequence and never uses the bump.
    j = 0
    m = len(str2)
    for c in str1:
        if j < m and str2[j] == c:
            j += 1
    return j == m
