def string_matching(words: list[str]) -> list[str]:
    # Wrong on purpose: only looks at the words listed after the current one.
    result = []
    for i, word in enumerate(words):
        for other in words[i + 1:]:
            if word in other:
                result.append(word)
                break
    return result
