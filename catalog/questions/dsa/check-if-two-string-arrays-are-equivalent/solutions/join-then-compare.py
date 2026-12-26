def array_strings_are_equal(word1: list[str], word2: list[str]) -> bool:
    text1 = text2 = ""
    for piece in word1:
        text1 += piece
    for piece in word2:
        text2 += piece
    same = text1 == text2
    return same
