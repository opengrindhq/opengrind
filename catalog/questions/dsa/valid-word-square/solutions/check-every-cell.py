def valid_word_square(words: list[str]) -> bool:
    n = len(words)
    for i in range(n):
        for j in range(len(words[i])):
            if j >= n or i >= len(words[j]) or words[j][i] != words[i][j]:
                return False
    return True
