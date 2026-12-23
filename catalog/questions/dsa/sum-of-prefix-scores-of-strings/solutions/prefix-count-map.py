def sum_prefix_scores(words):
    counts = {}
    for word in words:
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            counts[prefix] = counts.get(prefix, 0) + 1

    answer = []
    for word in words:
        total = 0
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            total += counts[prefix]
        answer.append(total)
    return answer
