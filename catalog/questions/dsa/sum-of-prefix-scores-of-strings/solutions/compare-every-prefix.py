def sum_prefix_scores(words):
    answer = []
    for word in words:
        total = 0
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            total += sum(1 for other in words if other.startswith(prefix))
        answer.append(total)
    return answer
