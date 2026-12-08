def most_common_word(paragraph: str, banned: list[str]) -> str:
    banned_set = set(banned)
    counts = {}
    word = []
    for ch in paragraph.lower() + " ":
        if "a" <= ch <= "z":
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
