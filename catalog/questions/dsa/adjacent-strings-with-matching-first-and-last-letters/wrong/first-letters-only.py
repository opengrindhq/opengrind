def matching_ends(words: list[str]) -> list[bool]:
    # Wrong on purpose: only the first letters are compared.
    result = []
    for i in range(len(words) - 1):
        a, b = words[i], words[i + 1]
        result.append(a[0] == b[0])
    return result
