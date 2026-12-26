def words_present(s: str, words: list[str]) -> list[bool]:
    # Wrong on purpose: only a whole piece of text between spaces counts.
    pieces = s.split()
    result = []
    for i, word in enumerate(words):
        found = word in pieces
        result.append(found)
    return result
