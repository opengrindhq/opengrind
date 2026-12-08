def word_wrap(words: list[str], width: int) -> int:
    # Wrong on purpose: the spaces between words are not counted.
    n = len(words)
    best = [0] * (n + 1)
    for start in range(n - 1, -1, -1):
        best[start] = None
        used = 0
        for end in range(start, n):
            used += len(words[end])
            if used > width:
                break
            cost = (width - used) ** 3
            candidate = cost + best[end + 1]
            if best[start] is None or candidate < best[start]:
                best[start] = candidate
    return best[0]
