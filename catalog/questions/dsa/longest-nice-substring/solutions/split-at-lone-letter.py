def longest_nice_substring(s):
    letters = set(s)
    for i, ch in enumerate(s):
        if ch.swapcase() not in letters:
            left = longest_nice_substring(s[:i])
            right = longest_nice_substring(s[i + 1:])
            return right if len(right) > len(left) else left
    return s
