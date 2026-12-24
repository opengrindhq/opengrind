def max_product(words: list[str]) -> int:
    best = 0
    n = len(words)
    for i in range(n - 1):
        for j in range(i + 1, n):
            left = set(words[i])
            right = set(words[j])
            shared = left & right
            if not shared:
                score = len(words[i]) * len(words[j])
                best = max(best, score)
    return best
