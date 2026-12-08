def valid_word_square(words: list[str]) -> bool:
    # Wrong on purpose: compares only positions inside the word count; slices never fail, so long rows slip through.
    n = len(words)
    for i in range(n):
        for j in range(n):
            if words[i][j:j + 1] != words[j][i:i + 1]:
                return False
    return True
