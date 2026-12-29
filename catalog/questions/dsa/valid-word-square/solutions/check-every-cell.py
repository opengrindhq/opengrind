def valid_word_square(words: list[str]) -> bool:
    n = len(words)
    for i in range(n):
        for j in range(len(words[i])):
            letter = words[i][j]
            # The partner is letter i of word j. That word may be missing, or too short.
            if j >= n or i >= len(words[j]):
                return False
            partner = words[j][i]
            if partner != letter:
                return False
    return True
