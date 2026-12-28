from collections import deque


def round_robin_ranking(companies: list[list[int]]) -> list[int]:
    lists = [sorted(c, reverse=True) for c in companies]
    taken = [0] * len(lists)
    turns = deque(i for i, c in enumerate(lists) if c)
    out = []
    while turns:
        i = turns.popleft()
        place = taken[i]
        product = lists[i][place]
        out.append(product)
        taken[i] += 1
        if taken[i] < len(lists[i]):
            turns.append(i)
    return out
