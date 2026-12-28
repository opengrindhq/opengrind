def count_highest_score_nodes(parents):
    n = len(parents)
    neighbours = [[] for _ in range(n)]
    for i in range(1, n):
        neighbours[i].append(parents[i])
        neighbours[parents[i]].append(i)
    best, count = 0, 0
    for removed in range(n):
        score = 1
        sizes = []
        # The piece each node is in: 0 until a walk reaches it, -1 for the removed node.
        piece = [0] * n
        piece[removed] = -1
        # Each neighbour of the removed node starts its own piece; the pieces never meet in a tree.
        for number, start in enumerate(neighbours[removed], 1):
            group = [start]
            for x in group:
                piece[x] = number
                group.extend([y for y in neighbours[x] if piece[y] == 0])
            sizes.append(len(group))
            score *= len(group)
        if score > best:
            best, count = score, 1
        elif score == best:
            count += 1
    return count
