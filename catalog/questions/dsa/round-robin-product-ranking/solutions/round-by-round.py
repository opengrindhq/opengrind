def round_robin_ranking(companies: list[list[int]]) -> list[int]:
    lists = [sorted(c, reverse=True) for c in companies]
    longest = max(len(c) for c in lists)
    out = []
    for place in range(longest):
        this_round = [c[place] for c in lists if place < len(c)]
        out.extend(this_round)
    return out
