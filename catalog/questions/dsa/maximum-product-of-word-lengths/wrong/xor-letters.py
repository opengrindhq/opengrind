def max_product(words: list[str]) -> int:
    # Wrong on purpose: XOR is non-zero for almost any two masks, not only for disjoint words.
    masks = []
    for word in words:
        mask = 0
        for ch in word:
            mask |= 1 << (ord(ch) - ord("a"))
        masks.append(mask)
    best = 0
    n = len(words)
    for i in range(n):
        for j in range(i + 1, n):
            if masks[i] ^ masks[j]:
                best = max(best, len(words[i]) * len(words[j]))
    return best
