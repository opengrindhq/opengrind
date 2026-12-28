def maximize_the_profit(n: int, offers: list[list[int]]) -> int:
    ending_at = [[] for _ in range(n)]  # ending_at[h]: the offers whose last house is h
    for offer in offers:
        ending_at[offer[1]].append((offer[0], offer[2]))
    best = [0] * (n + 1)  # best[k]: the most gold from the first k houses
    for end in range(n):
        best[end + 1] = best[end]  # no accepted offer ends at this house
        for start, gold in ending_at[end]:
            take = best[start] + gold  # the houses before this offer, then the offer
            best[end + 1] = max(best[end + 1], take)
    return best[n]
