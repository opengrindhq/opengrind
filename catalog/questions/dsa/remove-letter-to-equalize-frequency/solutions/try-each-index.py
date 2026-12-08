def equal_frequency(word: str) -> bool:
    for i in range(len(word)):
        rest = word[:i] + word[i + 1:]
        counts = {}
        for ch in rest:
            counts[ch] = counts.get(ch, 0) + 1
        if len(set(counts.values())) == 1:
            return True
    return False
