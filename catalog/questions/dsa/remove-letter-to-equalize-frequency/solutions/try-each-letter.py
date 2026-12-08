def equal_frequency(word: str) -> bool:
    counts = [0] * 26
    for ch in word:
        counts[ord(ch) - ord("a")] += 1
    for c in range(26):
        if counts[c] == 0:
            continue
        counts[c] -= 1
        present = {n for n in counts if n > 0}
        counts[c] += 1
        if len(present) == 1:
            return True
    return False
