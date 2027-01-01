def count_complete_substrings(word: str, k: int) -> int:
    total = 0
    for start in range(len(word)):
        counts = {}
        ends = []  # where the complete substrings that begin at start end
        for end in range(start, len(word)):
            if end > start:
                gap = abs(ord(word[end]) - ord(word[end - 1]))
                if gap > 2:
                    break
            counts[word[end]] = counts.get(word[end], 0) + 1
            if all(v == k for v in counts.values()):
                ends.append(end)
        total += len(ends)
    return total
