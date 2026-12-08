def count_binary_substrings(s: str) -> int:
    # Wrong on purpose: the longer neighbouring block is counted instead of the shorter one.
    prev = 0
    cur = 0
    total = 0
    for i in range(len(s)):
        cur += 1
        if i + 1 == len(s) or s[i + 1] != s[i]:
            if prev:
                total += max(prev, cur)
            prev = cur
            cur = 0
    return total
