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
            if (end - start + 1) - top > k:
                break
            best = max(best, end - start + 1)
    return best
