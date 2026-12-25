def max_score_sightseeing_pair(values):
    # The first two spots make the first pair. Carry the one with the larger rating plus position.
    best_left = max(values[0], values[1] + 1)
    answer = values[0] + values[1] - 1
    for j in range(2, len(values)):
        brings = best_left - j  # what the carried spot still adds here: its rating minus the steps
        score = brings + values[j]
        answer = max(answer, score)
        left_part = values[j] + j
        best_left = max(best_left, left_part)  # only after scoring, so no spot pairs with itself
    return answer
