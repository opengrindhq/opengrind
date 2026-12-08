def matching_ends(words: list[str]) -> list[bool]:
    # Wrong on purpose: only the first letters are compared.
    return [words[i][0] == words[i + 1][0] for i in range(len(words) - 1)]
