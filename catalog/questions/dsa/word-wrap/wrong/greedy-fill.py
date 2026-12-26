def word_wrap(words: list[str], width: int) -> int:
    # Wrong on purpose: pack each line as full as possible, then start the next.
    total = 0
    i, n = 0, len(words)
    while i < n:
        used = len(words[i])
        j = i + 1
        while j < n and used + 1 + len(words[j]) <= width:
            used += 1 + len(words[j])
            j += 1
        spare = width - used
        cost = spare ** 3
        total += cost
        i = j
    return total
