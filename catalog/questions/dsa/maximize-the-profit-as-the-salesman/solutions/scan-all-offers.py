def maximize_the_profit(n, offers):
    best = [0] * (n + 1)  # best[k]: the most gold from the first k houses
    for end in range(n):
        best[end + 1] = best[end]
        for start, stop, gold in offers:
            if stop == end:
                best[end + 1] = max(best[end + 1], best[start] + gold)
    return best[n]
