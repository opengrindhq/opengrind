def character_replacement(s, k):
    n = len(s)
    best = 0
    for start in range(n):
        count = [0] * 26
        top = 0
        for end in range(start, n):
            c = ord(s[end]) - 65
            count[c] += 1
            top = max(top, count[c])
            size = end - start + 1
            changes = size - top  # letters to change so the piece is one letter
            if changes > k:
                break
            best = max(best, size)
    return best
