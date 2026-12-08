def most_common_word(paragraph, banned):
    # Wrong on purpose: counts the words as written, so Ball and ball are two different words.
    banned_set = set(banned)
    counts = {}
    word = []
    for ch in paragraph + " ":
        if ("a" <= ch <= "z") or ("A" <= ch <= "Z"):
            word.append(ch)
        elif word:
            w = "".join(word)
            word = []
            if w not in banned_set:
                counts[w] = counts.get(w, 0) + 1
    best, best_count = "", 0
    for w, c in counts.items():
        if c > best_count:
            best, best_count = w, c
    return best
