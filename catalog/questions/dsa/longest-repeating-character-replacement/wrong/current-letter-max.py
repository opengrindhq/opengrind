def character_replacement(s, k):
    # Wrong on purpose: the best count is taken from the letter just added, not from the whole window.
    count = [0] * 26
    left = 0
    best = 0
    for right, ch in enumerate(s):
        c = ord(ch) - 65
        count[c] += 1
        top = count[c]
        while (right - left + 1) - top > k:
            count[ord(s[left]) - 65] -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
