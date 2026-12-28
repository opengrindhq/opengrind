def count_highest_score_nodes(parents):
    # Wrong on purpose: assumes every parent has a smaller label than its child.
    n = len(parents)
    size = [1] * n
    for i in range(n - 1, 0, -1):
        size[parents[i]] += size[i]
    children = [[] for _ in range(n)]
    for child in range(1, n):
        children[parents[child]].append(child)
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
