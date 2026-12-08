def closest_nodes(root, queries):
    # Wrong on purpose: a node equal to the query is treated as too big, so the lower neighbour skips it.
    answer = []
    for q in queries:
        lower = -1
        upper = -1
        node = root
        while node is not None:
            if node.val < q:
                lower = node.val
                node = node.right
            else:
                upper = node.val
                node = node.left
        answer.append([lower, upper])
    return answer
