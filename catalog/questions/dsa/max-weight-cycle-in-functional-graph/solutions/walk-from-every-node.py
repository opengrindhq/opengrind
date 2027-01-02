def max_cycle_weight(target: list[int], weight: list[int]) -> int:
    n = len(target)
    best = None
    for start in range(n):
        total = 0
        node = start
        # A cycle has at most n edges, so n steps are enough to come back.
        for steps in range(1, n + 1):
            total += weight[node]
            node = target[node]
            if node == start:
                if best is None or total > best:
                    best = total
                break
    return best
