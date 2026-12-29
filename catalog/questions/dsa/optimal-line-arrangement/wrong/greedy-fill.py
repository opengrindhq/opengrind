def max_score(lengths: list[int], k: int, m: int) -> int:
    # Wrong on purpose: fill each row as full as possible, then start the next one.
    score = 0
    start = 0
    n = len(lengths)
    while start < n:
        width = lengths[start]
        end = start + 1
        blanks = []
        while end < n and width + 1 + lengths[end] <= k:
            blanks.append(width)  # the place just after the words so far
            width += 1 + lengths[end]
            end += 1
        spare = k - width
        points = 1 if spare <= m else -1
        score += points
        start = end
    return score
