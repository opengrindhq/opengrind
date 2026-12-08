def character_replacement(s, k):
    count = [0] * 26
    left = 0
    top = 0  # the best letter count seen in any window so far
    for right, ch in enumerate(s):
        c = ord(ch) - 65
        count[c] += 1
        top = max(top, count[c])
        if (right - left + 1) - top > k:
            count[ord(s[left]) - 65] -= 1
            left += 1
    return len(s) - left
