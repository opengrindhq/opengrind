from collections import deque


def sort_items(n: int, m: int, group: list[int], before_items: list[list[int]]) -> list[int]:
    # Wrong on purpose: orders the items by their relations, then lines the groups up by number
    # and ignores the relations between groups.
    group_of = []
    spare = m
    for g in group:
        if g == -1:
            group_of.append(spare)
            spare += 1
        else:
            group_of.append(g)
    next_items = [[] for _ in range(n)]
    need = [0] * n
    for item in range(n):
        for before in before_items[item]:
            next_items[before].append(item)
            need[item] += 1
    queue = deque(i for i in range(n) if need[i] == 0)
    order = []
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in next_items[v]:
            need[w] -= 1
            if need[w] == 0:
                queue.append(w)
    if len(order) < n:
        return []
    buckets = {}
    for item in order:
        buckets.setdefault(group_of[item], []).append(item)
    result = []
    for g in sorted(buckets):
        result.extend(buckets[g])
    return result
