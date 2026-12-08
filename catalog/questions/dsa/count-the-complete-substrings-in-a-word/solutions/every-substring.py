def count_complete_substrings(word: str, k: int) -> int:
    total = 0
    for start in range(len(word)):
        counts = {}
        for end in range(start, len(word)):
            if end > start and abs(ord(word[end]) - ord(word[end - 1])) > 2:
                break
            counts[word[end]] = counts.get(word[end], 0) + 1
            if all(v == k for v in counts.values()):
                total += 1
    return total
