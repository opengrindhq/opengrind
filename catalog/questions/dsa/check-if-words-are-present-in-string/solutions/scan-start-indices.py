def words_present(s: str, words: list[str]) -> list[bool]:
    result = []
    for word in words:
        found = False
        for start in range(len(s) - len(word) + 1):
            if s[start:start + len(word)] == word:
                found = True
                break
        result.append(found)
    return result
