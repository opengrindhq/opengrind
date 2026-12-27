def sort_items(n: int, m: int, group: list[int], before_items: list[list[int]]) -> list[int]:
    # Each ungrouped item gets a group of its own, numbered after the real groups.
    group_of = list(group)
    spare = m
    for i in range(n):
        if group_of[i] == -1:
            group_of[i] = spare
            spare += 1
    total = spare

    item_next = [[] for _ in range(n)]
    item_need = [0] * n
    group_next = [[] for _ in range(total)]
    group_need = [0] * total
    for item in range(n):
        for before in before_items[item]:
            item_next[before].append(item)
            item_need[item] += 1
            before_group = group_of[before]
            item_group = group_of[item]
            if before_group != item_group:
                group_next[before_group].append(item_group)
                group_need[item_group] += 1

    item_order = order_nodes(item_next, item_need)
    group_order = order_nodes(group_next, group_need)
    if item_order is None or group_order is None:
        return []

    # Read in item order, so each group's members come out in item order too.
    members = [[] for _ in range(total)]
    for v in item_order:
        members[group_of[v]].append(v)
    result = []
    for placed in group_order:
        block = members[placed]
        result.extend(block)
    return result


def order_nodes(next_nodes, need):
    # One list is both the waiting line and the result. It starts with the free nodes. We walk it from
    # the front, and a node that becomes free is added at the end, so this same loop reaches it later.
    order = [v for v in range(len(need)) if need[v] == 0]
    for v in order:
        for w in next_nodes[v]:
            need[w] -= 1
            if need[w] == 0:
                order.append(w)
    return order if len(order) == len(need) else None
