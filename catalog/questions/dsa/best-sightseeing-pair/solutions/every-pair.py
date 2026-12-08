def max_score_sightseeing_pair(values):
    n = len(values)
    return max(values[i] + values[j] + i - j for i in range(n) for j in range(i + 1, n))
