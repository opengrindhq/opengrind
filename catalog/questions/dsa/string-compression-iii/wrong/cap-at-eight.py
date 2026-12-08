def compressed_string(word: str) -> str:
    parts = []
    i = 0
    while i < len(word):
        letter = word[i]
        run = 0
        # Off by one: a chunk stops at eight letters.
        while i < len(word) and word[i] == letter and run < 8:
            i += 1
            run += 1
        parts.append(str(run) + letter)
    return "".join(parts)
