def longest_nice_substring(s):
    best = ""
    for i in range(len(s)):
        for j in range(i + 1, len(s) + 1):
            part = s[i:j]
            if len(part) > len(best) and all(c.swapcase() in part for c in part):
                best = part
    return best
