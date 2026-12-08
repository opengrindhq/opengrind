def minimum_pushes(word):
    # Wrong on purpose: counts seven letters per press level instead of eight, as if one key were missing.
    counts = [0] * 26
    for ch in word:
        counts[ord(ch) - ord("a")] += 1
    counts.sort(reverse=True)
    total = 0
    for rank, count in enumerate(counts):
        total += count * (rank // 7 + 1)
    return total
