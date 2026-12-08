def count_highest_score_nodes(parents):
    n = len(parents)
    children = [[] for _ in range(n)]
    for i in range(1, n):
        children[parents[i]].append(i)
    # Breadth-first order: every node comes after its parent.
    order = [0]
    for node in order:
        order.extend(children[node])
    # Going backwards, every child is finished before its parent.
    size = [1] * n
    for node in reversed(order[1:]):
        size[parents[node]] += size[node]
    best, count = 0, 0
    for node in range(n):
        score = 1
        for child in children[node]:
            score *= size[child]
        up = n - size[node]
        if up:
            score *= up
        if score > best:
            best, count = score, 1
        elif score == best:
            count += 1
    return count
