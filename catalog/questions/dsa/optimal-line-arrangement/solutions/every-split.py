def max_score(lengths: list[int], k: int, m: int) -> int:
    n = len(lengths)
    # best[i] is the best score for the first i words, the ones before word i.
    best = [0] + [None] * n
    for end in range(1, n + 1):
        width = -1  # the first word added brings no blank with it
        for start in range(end - 1, -1, -1):
            width += lengths[start] + 1  # one more word at the front, and a blank
            spare = k - width
            if spare < 0:
                break  # more words only make the row wider
            points = 1 if spare <= m else -1
            total = best[start] + points
            if best[end] is None or total > best[end]:
                best[end] = total
    return best[n]
