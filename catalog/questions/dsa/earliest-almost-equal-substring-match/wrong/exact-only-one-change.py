def min_starting_index(s: str, pattern: str) -> int:
    # Wrong on purpose: only a window with exactly one differing letter is accepted, so exact matches are skipped.
    m = len(pattern)
    for i in range(len(s) - m + 1):
        differ = sum(1 for a, b in zip(s[i:i + m], pattern) if a != b)
        if differ == 1:
            return i
    return -1
