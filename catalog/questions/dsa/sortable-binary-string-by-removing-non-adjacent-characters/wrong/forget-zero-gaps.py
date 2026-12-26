def is_sortable(s: str) -> bool:
    # Wrong on purpose: only the right side of each cut is checked; 0s on the left may be neighbours.
    n = len(s)
    clean_right = [True] * (n + 1)
    for p in range(n - 2, -1, -1):
        clean_right[p] = clean_right[p + 1] and not (s[p] == '1' and s[p + 1] == '1')
    for p in range(n + 1):
        zero_then_one = 0 < p < n and s[p - 1] == '0' and s[p] == '1'
        if zero_then_one:
            continue
        if clean_right[p]:
            return True
    return False
