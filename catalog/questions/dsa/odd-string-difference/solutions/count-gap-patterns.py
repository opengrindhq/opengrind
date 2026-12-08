def odd_string(words: list[str]) -> str:
    keys = [tuple(ord(w[i + 1]) - ord(w[i]) for i in range(len(w) - 1)) for w in words]
    counts: dict[tuple[int, ...], int] = {}
    for key in keys:
        counts[key] = counts.get(key, 0) + 1
    for word, key in zip(words, keys):
        if counts[key] == 1:
            return word
    return ""
