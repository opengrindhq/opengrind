def longest_str_chain(words):
    # Wrong on purpose: only the word with its last letter removed counts as a parent.
    best = {}
    for word in sorted(words, key=len):
        top = 1 + best.get(word[:-1], 0)
        best[word] = max(best.get(word, 0), top)
    return max(best.values())
