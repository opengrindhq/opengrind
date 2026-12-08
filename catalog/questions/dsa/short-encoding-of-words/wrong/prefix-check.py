def minimum_length_encoding(words):
    # Wrong on purpose: a word is dropped when another word starts with it.
    unique = set(words)
    total = 0
    for word in unique:
        if not any(other != word and other.startswith(word) for other in unique):
            total += len(word) + 1
    return total
