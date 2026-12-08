def maximize_the_profit(n, offers):
    ending_at = [[] for _ in range(n)]
    for start, end, gold in offers:
        ending_at[end].append((start, gold))
    best = [0] * (n + 1)  # best[k]: the most gold from the first k houses
    for end in range(n):
        best[end + 1] = best[end]
        for start, gold in ending_at[end]:
            best[end + 1] = max(best[end + 1], best[start] + gold)
    return best[n]
