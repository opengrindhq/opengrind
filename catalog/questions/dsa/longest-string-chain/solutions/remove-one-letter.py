def longest_str_chain(words: list[str]) -> int:
    ordered = sorted(words, key=len)
    best = {}  # word -> the longest chain that ends at it
    for word in ordered:
        shorter = [word[:i] + word[i + 1:] for i in range(len(word))]
        top = 1  # the word alone
        for parent in shorter:
            if parent in best:
                top = max(top, best[parent] + 1)
        best[word] = max(best.get(word, 0), top)
    return max(best.values())
