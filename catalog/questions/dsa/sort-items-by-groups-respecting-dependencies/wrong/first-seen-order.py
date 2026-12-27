from collections import deque


def sort_items(n: int, m: int, group: list[int], before_items: list[list[int]]) -> list[int]:
    # Wrong on purpose: orders the items by their relations, then pulls each group together where its
    # first item stands. It never looks at the relations between groups.
    group_of = list(group)
    spare = m
    for i in range(n):
        if group_of[i] == -1:
            group_of[i] = spare
            spare += 1
    item_next = [[] for _ in range(n)]
    item_need = [len(before) for before in before_items]
    for item in range(n):
        for before in before_items[item]:
            item_next[before].append(item)
    queue = deque(v for v in range(n) if item_need[v] == 0)
    item_order = []
    while queue:
        taken = queue.popleft()
        item_order.append(taken)
        freed = []
        for later in item_next[taken]:
            item_need[later] -= 1
            if item_need[later] == 0:
                freed.append(later)
        queue.extend(freed)
    if len(item_order) < n:
        return []
    rank = {g: i for i, g in enumerate(dict.fromkeys(group_of[v] for v in item_order))}
    result = sorted(item_order, key=lambda v: rank[group_of[v]])
    return result
