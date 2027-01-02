def max_chosen(heights: list[int]) -> int:
    # Wrong on purpose: it only compares each value with the one just before it.
    values = sorted(heights)
    best = 0
    count = 0
    for i in range(len(values)):
        if i > 0 and values[i] - values[i - 1] > 5:
            count = 0
        count += 1
        best = max(best, count)
    return best
