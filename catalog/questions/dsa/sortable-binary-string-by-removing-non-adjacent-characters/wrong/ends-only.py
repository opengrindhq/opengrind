def is_sortable(s: str) -> bool:
    # Wrong on purpose: only try removing every 1 or every 0, never a cut in the middle.
    n = len(s)
    no_adjacent_ones = all(not (s[i] == '1' and s[i + 1] == '1') for i in range(n - 1))
    no_adjacent_zeros = all(not (s[i] == '0' and s[i + 1] == '0') for i in range(n - 1))
    return no_adjacent_ones or no_adjacent_zeros
