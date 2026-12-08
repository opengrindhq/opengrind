def character_replacement(s, k):
    # Wrong on purpose: the letter that leaves the window is never taken out of its count.
    count = [0] * 26
    left = 0
    top = 0
    for right, ch in enumerate(s):
        c = ord(ch) - 65
        count[c] += 1
        top = max(top, count[c])
        if (right - left + 1) - top > k:
            left += 1
    return len(s) - left
