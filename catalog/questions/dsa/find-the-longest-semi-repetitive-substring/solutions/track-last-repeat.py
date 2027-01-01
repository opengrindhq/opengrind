def longest_semi_repetitive_substring(s: str) -> int:
    best = 1
    start = 0
    last_repeat = -1  # second digit of the newest repeat seen so far
    for end in range(1, len(s)):
        if s[end] == s[end - 1]:
            if last_repeat != -1:
                # Two repeats is one too many: keep only the older repeat's second digit.
                start = last_repeat
            last_repeat = end
        length = end - start + 1
        best = max(best, length)
    return best
