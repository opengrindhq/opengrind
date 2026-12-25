def array_strings_are_equal(word1: list[str], word2: list[str]) -> bool:
    i = j = 0  # which piece each list is on
    a = b = 0  # which letter inside that piece
    while i < len(word1) and j < len(word2):
        letter1 = word1[i][a]
        letter2 = word2[j][b]
        if letter1 != letter2:
            return False
        a += 1
        b += 1
        if a == len(word1[i]):
            i += 1
            a = 0
        if b == len(word2[j]):
            j += 1
            b = 0
    return i == len(word1) and j == len(word2)
