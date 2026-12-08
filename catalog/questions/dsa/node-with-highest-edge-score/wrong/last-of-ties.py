def edge_score(edges: list[int]) -> int:
    # Wrong on purpose: on a tie, the later node replaces the earlier one.
    score = [0] * len(edges)
    for label, target in enumerate(edges):
        score[target] += label
    best = 0
    for node in range(1, len(edges)):
        if score[node] >= score[best]:
            best = node
    return best
