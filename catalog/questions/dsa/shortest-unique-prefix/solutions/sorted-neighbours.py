def shortest_unique_prefix(words: list[str]) -> list[str]:
    n = len(words)
    order = sorted(range(n), key=lambda i: words[i])
    ordered = [words[i] for i in order]
    result = [""] * n
    for pos in range(n):
        word = ordered[pos]
        before = shared_length(ordered[pos - 1], word) if pos > 0 else 0
        after = shared_length(word, ordered[pos + 1]) if pos + 1 < n else 0
        longest = max(before, after)
        i = order[pos]
        result[i] = word[:longest + 1]
    return result


def shared_length(a: str, b: str) -> int:
    length = 0
    while length < len(a) and length < len(b) and a[length] == b[length]:
        length += 1
    return length
