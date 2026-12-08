def most_popular_creator(creators: list[str], ids: list[str], views: list[int]) -> list[list[str]]:
    total: dict[str, int] = {}
    best: dict[str, tuple[int, str]] = {}
    for creator, video_id, count in zip(creators, ids, views):
        total[creator] = total.get(creator, 0) + count
        # The smallest key wins: the most views, then the smallest id.
        key = (-count, video_id)
        if creator not in best or key < best[creator]:
            best[creator] = key
    top = max(total.values())
    return [[creator, best[creator][1]] for creator in total if total[creator] == top]
