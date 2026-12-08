def array_strings_are_equal(word1, word2):
    # Wrong on purpose: pieces are paired by position, as if every cut had to match.
    return len(word1) == len(word2) and all(a == b for a, b in zip(word1, word2))
