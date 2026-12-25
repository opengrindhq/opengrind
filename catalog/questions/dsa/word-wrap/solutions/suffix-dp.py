def word_wrap(words: list[str], width: int) -> int:
    n = len(words)
    # best[i] is the least cost for the words from i to the end.
    best = [None] * n + [0]
    for start in range(n - 1, -1, -1):
        used = 0  # the line's length so far
        for end in range(start, n):
            if end > start:
                used += 1  # the space before this word
            used += len(words[end])
            spare = width - used
            if spare < 0:
                break  # adding more words only makes the line longer
            cost = spare ** 3
            tail = end + 1
            after = best[tail]
            total = cost + after
            if best[start] is None or total < best[start]:
                best[start] = total
    return best[0]
