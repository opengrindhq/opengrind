def find_all_concatenated_words_in_a_dict(words):
    # Wrong on purpose: always cuts off the longest listed prefix, and never tries a shorter one.
    pool = set(words)
    out = []
    for w in words:
        rest = w
        pieces = 0
        while rest:
            cut = next((k for k in range(len(rest), 0, -1) if rest[:k] in pool and rest[:k] != w), 0)
            if cut == 0:
                break
            rest = rest[cut:]
            pieces += 1
        if not rest and pieces >= 2:
            out.append(w)
    return out
