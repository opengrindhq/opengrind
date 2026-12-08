def max_score(lengths: list[int], k: int, m: int) -> int:
    # Wrong on purpose: fill each line as full as possible, then start the next one.
    score = 0
    i = 0
    n = len(lengths)
    while i < n:
        width = lengths[i]
        j = i + 1
        while j < n and width + 1 + lengths[j] <= k:
            width += 1 + lengths[j]
            j += 1
        score += 1 if k - width <= m else -1
        i = j
    return score
