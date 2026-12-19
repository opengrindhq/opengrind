def character_replacement(s, k):
    count = [0] * 26
    left = 0
    top = 0  # the most times one letter has filled the window so far
    for right, ch in enumerate(s):
        c = ord(ch) - 65
        count[c] += 1
        top = max(top, count[c])
        size = right - left + 1  # the window with the new letter in it
        changes = size - top  # letters to change so the window is one letter
        if changes > k:
            count[ord(s[left]) - 65] -= 1
            left += 1
        length = right - left + 1  # the window kept: the longest fit found so far
    return len(s) - left
