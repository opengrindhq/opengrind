def min_distance(word1: str, word2: str) -> int:
    # Wrong on purpose: compares letter counts and ignores the order of the letters.
    counts = [0] * 26
    for ch in word1:
        counts[ord(ch) - ord("a")] += 1
    for ch in word2:
        counts[ord(ch) - ord("a")] -= 1
    return sum(abs(c) for c in counts)
