def longest_semi_repetitive_substring(s: str) -> int:
    # Wrong on purpose: a new repeat restarts the window at its first digit.
    best = 1
    start = 0
    last_repeat = -1
    for end in range(1, len(s)):
        if s[end] == s[end - 1]:
            if last_repeat != -1:
                start = end - 1
            last_repeat = end
        best = max(best, end - start + 1)
    return best
