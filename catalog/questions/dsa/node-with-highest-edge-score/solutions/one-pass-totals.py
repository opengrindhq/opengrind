def edge_score(edges: list[int]) -> int:
    score = [0] * len(edges)
    for label, target in enumerate(edges):
        score[target] += label
    best = 0
    for node in range(1, len(edges)):
        top = score[best]
        if score[node] > top:
            best = node
    return best
