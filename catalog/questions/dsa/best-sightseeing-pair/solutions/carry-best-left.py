def max_score_sightseeing_pair(values):
    # Each later spot is scored against the best earlier spot, measured as rating plus position.
    best_left = max(values[0], values[1] + 1)
    answer = values[0] + values[1] - 1
    for j in range(2, len(values)):
        answer = max(answer, best_left + values[j] - j)
        best_left = max(best_left, values[j] + j)
    return answer
