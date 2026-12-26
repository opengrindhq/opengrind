def string_matching(words: list[str]) -> list[str]:
    # Wrong on purpose: keeps a word only when another word starts with it.
    result = []
    for i, word in enumerate(words):
        for j, other in enumerate(words):
            if i != j and other.startswith(word):
                result.append(word)
                break
    return result
