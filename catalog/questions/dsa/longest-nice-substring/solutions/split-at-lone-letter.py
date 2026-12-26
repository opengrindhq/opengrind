def longest_nice_substring(s):
    letters = set(s)
    for i, ch in enumerate(s):
        other = ch.swapcase()
        lone = other not in letters
        if lone:
            # No nice substring can contain this letter, so solve each side on its own.
            left = longest_nice_substring(s[:i])
            right = longest_nice_substring(s[i + 1:])
            return right if len(right) > len(left) else left
    return s
