def string_matching(words: list[str]) -> list[str]:
    # Wrong on purpose: looks for each word only in the words listed after it.
    result = []
    for i, word in enumerate(words):
        for other in words[i + 1:]:
            if word in other:
                result.append(word)
                break
    return result
