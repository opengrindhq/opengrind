def count_highest_score_nodes(parents):
    n = len(parents)
    adj = [[] for _ in range(n)]
    for i in range(1, n):
        adj[i].append(parents[i])
        adj[parents[i]].append(i)
    best, count = 0, 0
    for removed in range(n):
        score = 1
        seen = [False] * n
        seen[removed] = True
        # Each neighbour of the removed node starts its own piece; the pieces never meet in a tree.
        for start in adj[removed]:
            seen[start] = True
            stack, size = [start], 0
            while stack:
                x = stack.pop()
                size += 1
                for y in adj[x]:
                    if not seen[y]:
                        seen[y] = True
                        stack.append(y)
            score *= size
        if score > best:
            best, count = score, 1
        elif score == best:
            count += 1
    return count
