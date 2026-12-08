def sum_prefix_scores(words):
    # Wrong on purpose: an off-by-one in the scan, so only the words from the current position onward count.
    answer = []
    for i, word in enumerate(words):
        total = 0
        for length in range(1, len(word) + 1):
            prefix = word[:length]
            total += sum(1 for other in words[i:] if other.startswith(prefix))
        answer.append(total)
    return answer
