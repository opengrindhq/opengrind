def max_score_sightseeing_pair(values):
    best = 0  # every neighbouring pair scores at least 1 + 1 - 1 = 1
    n = len(values)
    for i in range(n):
        for j in range(i + 1, n):
            steps = j - i
            score = values[i] + values[j] - steps
            best = max(best, score)
    return best
