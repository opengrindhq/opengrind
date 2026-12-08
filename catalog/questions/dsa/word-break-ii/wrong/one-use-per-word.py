def word_break(s: str, word_dict: list[str]) -> list[str]:
    # Wrong on purpose: treats each dictionary word as usable only once in a sentence.
    words = set(word_dict)
    results = []

    def go(start, used, pieces):
        if start == len(s):
            results.append(" ".join(pieces))
            return
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece in words and piece not in used:
                go(end, used | {piece}, pieces + [piece])

    go(0, frozenset(), [])
    return results
