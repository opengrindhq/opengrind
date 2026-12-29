def valid_word_square(words: list[str]) -> bool:
    n = len(words)
    for k in range(n):
        row = words[k]
        column = ""
        for word in words:
            if k < len(word):
                column += word[k]
        if column != row:
            return False
    return True
