def maximize_the_profit(n: int, offers: list[list[int]]) -> int:
    best = [0] * (n + 1)  # best[k]: the most gold from the first k houses
    for end in range(n):
        best[end + 1] = best[end]  # no accepted offer ends at this house
        for i, (start, stop, gold) in enumerate(offers):
            if stop == end:
                take = best[start] + gold  # the houses before this offer, then the offer
                best[end + 1] = max(best[end + 1], take)
    return best[n]
