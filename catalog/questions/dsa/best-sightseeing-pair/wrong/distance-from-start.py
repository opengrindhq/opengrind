def max_score_sightseeing_pair(values):
    # Wrong on purpose: keeps the highest earlier rating, and measures the distance from the start of the route, not from that spot.
    tallest = values[0]
    answer = None
    for j in range(1, len(values)):
        score = tallest + values[j] - j
        answer = score if answer is None else max(answer, score)
        tallest = max(tallest, values[j])
    return answer
