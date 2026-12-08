def count_distinct_substrings(s: str) -> int:
    # Wrong on purpose: compares each suffix only with the one before it in the original order.
    total = 0
    prev = ''
    for i in range(len(s)):
        cur = s[i:]
        common = 0
        while common < min(len(prev), len(cur)) and prev[common] == cur[common]:
            common += 1
        total += len(cur) - common
        prev = cur
    return total + 1
