def most_popular_creator(creators: list[str], ids: list[str], views: list[int]) -> list[list[str]]:
    total: dict[str, int] = {}
    best: dict[str, int] = {}  # creator -> index of their best video
    for i, creator in enumerate(creators):
        before = total.get(creator, 0)
        total[creator] = before + views[i]
        if creator not in best:
            best[creator] = i
        old = best[creator]
        # More views win. On equal views, the smaller id wins.
        if views[i] > views[old] or (views[i] == views[old] and ids[i] < ids[old]):
            best[creator] = i
    top = max(total.values())
    answer: list[list[str]] = []
    for name, views_sum in total.items():
        video = best[name]
        if views_sum == top:
            answer.append([name, ids[video]])
    return answer
