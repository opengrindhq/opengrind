def placed_coins(edges: list[list[int]], cost: list[int]) -> list[int]:
    n = len(cost)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Walk from the root: a node's children are its neighbours without its parent.
    children = adj
    todo = [0]
    while todo:
        v = todo.pop()
        for w in children[v]:
            children[w].remove(v)
        todo.extend(children[v])
    coins = []
    for v in range(n):
        subtree = [v]
        for x in subtree:  # the list grows as it is read, until nothing is left below
            subtree.extend(children[x])
        ranked = sorted(subtree, key=lambda x: cost[x])
        if len(ranked) < 3:
            triple = []
            best = 1
        else:
            low = ranked[:2]
            top = ranked[-3:]
            third, second, largest = cost[top[0]], cost[top[1]], cost[top[2]]
            smallest, next_smallest = cost[low[0]], cost[low[1]]
            product_top = largest * second * third
            product_mixed = largest * smallest * next_smallest
            triple = top if product_top >= product_mixed else [low[0], low[1], top[2]]
            best = max(cost[triple[0]] * cost[triple[1]] * cost[triple[2]], 0)
        coins.append(best)
    return coins
