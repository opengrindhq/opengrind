def longest_nice_substring(s):
    best = ""
    for i in range(len(s)):
        for j in range(i + 1, len(s) + 1):
            part = s[i:j]
            letters = set(part)
            if len(part) > len(best) and all(ch.swapcase() in letters for ch in part):
                best = part
    return best
