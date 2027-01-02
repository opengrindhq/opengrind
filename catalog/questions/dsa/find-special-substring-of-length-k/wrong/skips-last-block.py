def has_special_substring(s: str, k: int) -> bool:
    # Wrong on purpose: a block is only checked when a different letter follows it.
    start = 0
    for i in range(1, len(s)):
        if s[i] != s[start]:
            length = i - start
            if length == k:
                return True
            start = i
    return False
