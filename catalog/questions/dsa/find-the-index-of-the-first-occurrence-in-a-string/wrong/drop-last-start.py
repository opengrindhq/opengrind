def str_str(haystack: str, needle: str) -> int:
    # Wrong on purpose: the loop stops one start early, so a match at the very end is missed.
    n, m = len(haystack), len(needle)
    for start in range(n - m):
        k = 0
        while k < m and haystack[start + k] == needle[k]:
            k += 1
        if k == m:
            return start
    return -1
