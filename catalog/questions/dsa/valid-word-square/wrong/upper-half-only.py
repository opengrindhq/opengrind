def valid_word_square(words: list[str]) -> bool:
    # Wrong on purpose: walks only the letters right of the diagonal, so an extra letter left of it is never seen.
    n = len(words)
    for i in range(n):
        for j in range(i + 1, len(words[i])):
            if j >= n or i >= len(words[j]) or words[j][i] != words[i][j]:
                return False
    return True
