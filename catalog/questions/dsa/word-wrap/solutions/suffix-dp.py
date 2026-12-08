def word_wrap(words: list[str], width: int) -> int:
    n = len(words)
    # best[i] is the least cost for the words from i to the end.
    best = [0] * (n + 1)
    for start in range(n - 1, -1, -1):
        best[start] = None
        used = -1  # the line's length so far, counting one space per word
        for end in range(start, n):
            used += len(words[end]) + 1
            if used > width:
                break
            cost = (width - used) ** 3
            candidate = cost + best[end + 1]
            if best[start] is None or candidate < best[start]:
                best[start] = candidate
    return best[0]
