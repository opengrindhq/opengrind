def array_strings_are_equal(word1, word2):
    # Wrong on purpose: pieces are paired by position, as if every cut had to match.
    same = len(word1) == len(word2)
    for piece1, piece2 in zip(word1, word2):
        if piece1 != piece2:
            same = False
    return same
