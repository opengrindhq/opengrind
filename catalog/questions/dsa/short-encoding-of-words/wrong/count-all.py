def minimum_length_encoding(words):
    # Wrong on purpose: every word gets its own spot, even when it repeats or is an ending of another word.
    return sum(len(word) + 1 for word in words)
