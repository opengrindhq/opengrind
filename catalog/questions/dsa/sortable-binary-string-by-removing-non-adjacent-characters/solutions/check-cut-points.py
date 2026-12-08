def is_sortable(s: str) -> bool:
    n = len(s)
    # clean_left[p]: the first p characters have no two side-by-side zeros.
    clean_left = [True] * (n + 1)
    for p in range(2, n + 1):
        clean_left[p] = clean_left[p - 1] and not (s[p - 2] == '0' and s[p - 1] == '0')
    # clean_right[p]: the characters from index p on have no two side-by-side ones.
    clean_right = [True] * (n + 1)
    for p in range(n - 2, -1, -1):
        clean_right[p] = clean_right[p + 1] and not (s[p] == '1' and s[p + 1] == '1')
    for p in range(n + 1):
        if 0 < p < n and s[p - 1] == '0' and s[p] == '1':
            continue
        if clean_left[p] and clean_right[p]:
            return True
    return False
