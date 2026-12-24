def most_common_word(paragraph, banned):
    # Wrong on purpose: splits on spaces only, so ball, and ball are different words.
    banned_set = set(banned)
    counts = {}
    pieces = paragraph.lower().split(" ")
    for token in pieces:
        if token and token not in banned_set:
            counts[token] = counts.get(token, 0) + 1
    best, best_count = "", 0
    for w, c in counts.items():
        if c > best_count:
            best, best_count = w, c
    return best
