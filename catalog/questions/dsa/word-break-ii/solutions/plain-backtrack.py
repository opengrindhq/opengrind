def word_break(s: str, word_dict: list[str]) -> list[str]:
    words = set(word_dict)
    results = []

    def go(start, pieces):
        if start == len(s):
            results.append(" ".join(pieces))
            return
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece in words:
                go(end, pieces + [piece])

    go(0, [])
    return results
