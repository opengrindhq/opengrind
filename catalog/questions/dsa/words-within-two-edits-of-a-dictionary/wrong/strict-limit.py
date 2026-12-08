def two_edit_words(queries: list[str], dictionary: list[str]) -> list[str]:
    # Wrong on purpose: the limit is strict, so a word exactly two changes away is dropped.
    result = []
    for word in queries:
        for candidate in dictionary:
            differences = sum(1 for a, b in zip(word, candidate) if a != b)
            if differences < 2:
                result.append(word)
                break
    return result
