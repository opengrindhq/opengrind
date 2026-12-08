def sum_prefix_scores(words):
    # Wrong on purpose: counts each distinct word once, however many copies are in the list.
    unique = list(set(words))
    answer = []
    for word in words:
        total = 0
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            total += sum(1 for other in unique if other.startswith(prefix))
        answer.append(total)
    return answer
