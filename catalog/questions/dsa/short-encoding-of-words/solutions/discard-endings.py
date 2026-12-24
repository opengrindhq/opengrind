def minimum_length_encoding(words):
    alive = set(words)
    for word in words:
        # Every shorter ending of a word is already written inside it, so it needs no spot of its own.
        for start in range(1, len(word)):
            ending = word[start:]
            alive.discard(ending)
    return sum(len(word) + 1 for word in alive)
