def longest_well_performing(hours: list[int]) -> int:
    n = len(hours)
    # score[i] is tiring minus restful days among the first i days. Days i+1 to j are well-performing
    # exactly when score[j] > score[i].
    score = [0] * (n + 1)
    for i, h in enumerate(hours):
        score[i + 1] = score[i] + (1 if h > 8 else -1)
    # A start is only worth keeping if its score is lower than every score before it.
    starts = [0]
    for i in range(1, n + 1):
        if score[i] < score[starts[-1]]:
            starts.append(i)
    best = 0
    # From the last end back, the first end above a start is its farthest one, so that start is done.
    for j in range(n, -1, -1):
        while starts and score[j] > score[starts[-1]]:
            start = starts.pop()
            length = j - start
            best = max(best, length)
    return best
