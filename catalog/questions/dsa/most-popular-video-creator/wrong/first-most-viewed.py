def most_popular_creator(creators: list[str], ids: list[str], views: list[int]) -> list[list[str]]:
    # Wrong on purpose: among tied videos, the first one in the list wins, whatever its id.
    total: dict[str, int] = {}
    best: dict[str, tuple[int, str]] = {}
    for creator, video_id, count in zip(creators, ids, views):
        total[creator] = total.get(creator, 0) + count
        if creator not in best or count > best[creator][0]:
            best[creator] = (count, video_id)
    top = max(total.values())
    return [[creator, best[creator][1]] for creator in total if total[creator] == top]
