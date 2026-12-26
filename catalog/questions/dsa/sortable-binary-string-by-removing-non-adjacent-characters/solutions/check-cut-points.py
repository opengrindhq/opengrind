def is_sortable(s: str) -> bool:
    n = len(s)
    # clean_left[p]: no two 0s left of cut p are neighbours.
    clean_left = [True] * (n + 1)
    for p in range(2, n + 1):
        clean_left[p] = clean_left[p - 1] and not (s[p - 2] == '0' and s[p - 1] == '0')
    # clean_right[p]: no two 1s right of cut p are neighbours.
    clean_right = [True] * (n + 1)
    for p in range(n - 2, -1, -1):
        clean_right[p] = clean_right[p + 1] and not (s[p] == '1' and s[p + 1] == '1')
    for p in range(n + 1):
        zero_then_one = 0 < p < n and s[p - 1] == '0' and s[p] == '1'
        if zero_then_one:
            continue
        if clean_left[p] and clean_right[p]:
            return True
    return False
