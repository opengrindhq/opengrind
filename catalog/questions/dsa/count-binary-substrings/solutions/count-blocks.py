def count_binary_substrings(s: str) -> int:
    prev = 0  # length of the block before the current one
    cur = 0  # length of the current block
    total = 0
    for i in range(len(s)):
        cur += 1
        if i + 1 == len(s) or s[i + 1] != s[i]:
            total += min(prev, cur)
            prev = cur
            cur = 0
    return total
