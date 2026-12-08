def longest_nice_substring(s):
    # Wrong on purpose: a run counts as nice if it has some upper-case and some lower-case letters.
    best = ""
    for i in range(len(s)):
        for j in range(i + 1, len(s) + 1):
            part = s[i:j]
            if len(part) > len(best) and any(c.islower() for c in part) and any(c.isupper() for c in part):
                best = part
    return best
