def minimum_length_encoding(words):
    # Wrong on purpose: a word is dropped only if a word already kept ends with it.
    kept = []
    for word in words:
        if any(other.endswith(word) for other in kept):
            continue
        kept.append(word)
    return sum(len(word) + 1 for word in kept)
