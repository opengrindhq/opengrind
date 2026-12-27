def check_partitioning(s: str) -> bool:
    n = len(s)
    prefix_ok, suffix_ok = [], []
    for i in range(n):
        first, last = s[:i + 1], s[i:]
        prefix_ok.append(first == first[::-1])  # a first piece may end at i
        suffix_ok.append(last == last[::-1])    # a last piece may start at i
    for center in range(n):
        # The middle piece grows from the letter at center, then from the gap after it.
        for left, right in ((center, center), (center, center + 1)):
            while left >= 0 and right < n and s[left] == s[right]:
                before, after = left - 1, right + 1
                if before >= 0 and after < n:  # room for a first and a last piece
                    if prefix_ok[before] and suffix_ok[after]:
                        return True
                left, right = before, after
    return False
