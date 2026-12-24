def max_product(words: list[str]) -> int:
    n = len(words)
    masks = [0] * n
    for i, word in enumerate(words):
        mask = 0
        for ch in word:
            mask |= 1 << (ord(ch) - ord("a"))
        masks[i] = mask
    best = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            left = masks[i]
            right = masks[j]
            both = left & right
            if both == 0:
                score = len(words[i]) * len(words[j])
                best = max(best, score)
    return best
