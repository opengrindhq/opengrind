def longest_semi_repetitive_substring(s: str) -> int:
    best = 1
    start = 0
    last_repeat = -1  # right-hand index of the newest repeat seen so far
    for end in range(1, len(s)):
        if s[end] == s[end - 1]:
            if last_repeat != -1:
                # The older repeat must leave the window before the newer one can stay.
                start = last_repeat
            last_repeat = end
        best = max(best, end - start + 1)
    return best
