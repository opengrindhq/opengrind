def edge_score(edges: list[int]) -> int:
    best, best_score = 0, -1
    for node in range(len(edges)):
        total = sum(label for label, target in enumerate(edges) if target == node)
        if total > best_score:
            best, best_score = node, total
    return best
