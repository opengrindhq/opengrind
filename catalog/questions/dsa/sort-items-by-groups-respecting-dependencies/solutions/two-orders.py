from collections import deque


def sort_items(n: int, m: int, group: list[int], before_items: list[list[int]]) -> list[int]:
    # Each ungrouped item gets a group of its own, numbered after the real groups.
    group_of = []
    spare = m
    for g in group:
        if g == -1:
            group_of.append(spare)
            spare += 1
        else:
            group_of.append(g)
    total = spare

    item_next = [[] for _ in range(n)]
    item_need = [0] * n
    group_next = [[] for _ in range(total)]
    group_need = [0] * total
    for item in range(n):
        for before in before_items[item]:
            item_next[before].append(item)
            item_need[item] += 1
            if group_of[before] != group_of[item]:
                group_next[group_of[before]].append(group_of[item])
                group_need[group_of[item]] += 1

    item_order = order_nodes(range(n), item_next, item_need)
    group_order = order_nodes(range(total), group_next, group_need)
    if item_order is None or group_order is None:
        return []

    members = [[] for _ in range(total)]
    for item in item_order:
        members[group_of[item]].append(item)
    result = []
    for g in group_order:
        result.extend(members[g])
    return result


def order_nodes(nodes, next_nodes, need):
    queue = deque(v for v in nodes if need[v] == 0)
    order = []
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in next_nodes[v]:
            need[w] -= 1
            if need[w] == 0:
                queue.append(w)
    return order if len(order) == len(nodes) else None
