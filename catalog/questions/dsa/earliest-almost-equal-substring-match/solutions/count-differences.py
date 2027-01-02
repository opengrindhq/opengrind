def min_starting_index(s: str, pattern: str) -> int:
    n, m = len(s), len(pattern)
    for start in range(n - m + 1):
        first = m  # where the first different letter is; m while there is none
        k = 0
        while k < m:
            if s[start + k] != pattern[k]:
                if first < m:
                    break  # a second difference: this start fails
                first = k
            k += 1
        if k == m:
            return start
    return -1
