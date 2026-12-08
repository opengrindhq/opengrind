def compressed_string(word: str) -> str:
    parts = []
    i = 0
    while i < len(word):
        letter = word[i]
        run = 0
        # A chunk holds at most nine letters, so a longer stretch is split across chunks.
        while i < len(word) and word[i] == letter and run < 9:
            i += 1
            run += 1
        parts.append(str(run) + letter)
    return "".join(parts)
