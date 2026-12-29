def valid_word_square(words: list[str]) -> bool:
    # Wrong on purpose: compares row 0 with column 0 and trusts the rest.
    column = "".join(word[0] for word in words)
    return column == words[0]
