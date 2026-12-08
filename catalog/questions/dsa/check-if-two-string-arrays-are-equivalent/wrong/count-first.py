def array_strings_are_equal(word1, word2):
    # Wrong on purpose: a different number of pieces is treated as a mismatch.
    if len(word1) != len(word2):
        return False
    return "".join(word1) == "".join(word2)
