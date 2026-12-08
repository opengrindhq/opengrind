def longest_nice_substring(s):
    # Wrong on purpose: the inner loop stops one short, so no run ever ends on the last character.
    best = ""
    for i in range(len(s)):
        for j in range(i + 1, len(s)):
            part = s[i:j]
            if len(part) > len(best) and all(c.swapcase() in part for c in part):
                best = part
    return best
