def word_break(s: str, word_dict: list[str]) -> list[str]:
    # Wrong on purpose: at each step it takes the longest word that fits and never goes back.
    words = set(word_dict)
    pieces = []
    start = 0
    while start < len(s):
        for end in range(len(s), start, -1):
            if s[start:end] in words:
                pieces.append(s[start:end])
                start = end
                break
        else:
            return []
    return [" ".join(pieces)]
