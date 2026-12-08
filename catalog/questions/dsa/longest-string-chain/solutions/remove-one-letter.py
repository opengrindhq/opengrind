def longest_str_chain(words: list[str]) -> int:
    best = {}
    for word in sorted(words, key=len):
        top = 1
        for i in range(len(word)):
            shorter = word[:i] + word[i + 1:]
            if shorter in best:
                top = max(top, best[shorter] + 1)
        best[word] = max(best.get(word, 0), top)
    return max(best.values())
