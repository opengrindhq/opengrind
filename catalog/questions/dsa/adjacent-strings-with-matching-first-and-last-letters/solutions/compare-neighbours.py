def matching_ends(words: list[str]) -> list[bool]:
    result = []
    for i in range(len(words) - 1):
        a, b = words[i], words[i + 1]
        result.append(a[0] == b[0] and a[-1] == b[-1])
    return result
