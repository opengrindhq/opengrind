def sum_prefix_scores(words):
    answer = []
    for word in words:
        total = 0
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            matches = [i for i, other in enumerate(words) if other.startswith(prefix)]
            score = len(matches)
            total += score
        answer.append(total)
    return answer
