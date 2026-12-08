def _shared(a: str, b: str) -> int:
    n = 0
    while n < len(a) and n < len(b) and a[n] == b[n]:
        n += 1
    return n


def shortest_unique_prefix(words: list[str]) -> list[str]:
    # Wrong on purpose: only compares each word with the one just before it in sorted order.
    order = sorted(range(len(words)), key=lambda i: words[i])
    result = [''] * len(words)
    for pos, i in enumerate(order):
        shared = 0
        if pos > 0:
            shared = _shared(words[order[pos - 1]], words[i])
        result[i] = words[i][: shared + 1]
    return result
