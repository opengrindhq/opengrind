def compressed_string(word: str) -> str:
    parts = []
    i = 0
    while i < len(word):
        j = i
        while j < len(word) and word[j] == word[i]:
            j += 1
        parts.append(str(j - i) + word[i])
        i = j
    return "".join(parts)
