def two_edit_words(queries: list[str], dictionary: list[str]) -> list[str]:
    result = []
    for word in queries:
        for candidate in dictionary:
            mismatches = 0
            for i in range(len(word)):
                if word[i] != candidate[i]:
                    mismatches += 1
                    if mismatches > 2:
                        break
            if mismatches <= 2:
                result.append(word)
                break
    return result
