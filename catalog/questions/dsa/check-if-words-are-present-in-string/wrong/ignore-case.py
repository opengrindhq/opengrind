def words_present(s: str, words: list[str]) -> list[bool]:
    # Wrong on purpose: compares lower-case copies, so capitals no longer count.
    lowered = s.lower()
    result = []
    for i, word in enumerate(words):
        low_word = word.lower()
        at = lowered.find(low_word)
        found = at >= 0
        result.append(found)
    return result
