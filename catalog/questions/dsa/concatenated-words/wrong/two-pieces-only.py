def find_all_concatenated_words_in_a_dict(words):
    # Wrong on purpose: only checks whether a word splits into exactly two listed words.
    pool = set(words)
    out = []
    for w in words:
        for k in range(1, len(w)):
            if w[:k] in pool and w[k:] in pool:
                out.append(w)
                break
    return out
