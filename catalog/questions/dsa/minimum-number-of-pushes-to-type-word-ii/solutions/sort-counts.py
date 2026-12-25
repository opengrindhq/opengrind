def minimum_pushes(word):
    counts = [0] * 26
    for ch in word:
        counts[ord(ch) - ord("a")] += 1
    counts.sort(reverse=True)
    total = 0
    for rank, count in enumerate(counts):
        # Eight keys, so the first eight letters cost one press, the next eight two, and so on.
        presses = rank // 8 + 1
        cost = count * presses
        total += cost
    return total
