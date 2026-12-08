def sparse_search(words: list[str], target: str) -> int:
    lo, hi = 0, len(words) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        m = mid
        while m >= lo and words[m] == '':
            m -= 1
        if m < lo:
            lo = mid + 1
            continue
        if words[m] == target:
            return m
        if words[m] < target:
            lo = mid + 1
        else:
            hi = m - 1
    return -1
