def is_sortable(s: str) -> bool:
    # Wrong on purpose: only the right side of each cut is checked; zeros on the left may sit side by side.
    n = len(s)
    clean_right = [True] * (n + 1)
    for p in range(n - 2, -1, -1):
        clean_right[p] = clean_right[p + 1] and not (s[p] == '1' and s[p + 1] == '1')
    for p in range(n + 1):
        if 0 < p < n and s[p - 1] == '0' and s[p] == '1':
            continue
        if clean_right[p]:
            return True
    return False
