def split_words_by_separator(words: list[str], separator: str) -> list[str]:
    result = []
    for word in words:
        piece = []
        for ch in word:
            if ch == separator:
                if piece:
                    result.append("".join(piece))
                    piece = []
            else:
                piece.append(ch)
        if piece:
            result.append("".join(piece))
    return result
