def max_cycle_weight(target: list[int], weight: list[int]) -> int:
    n = len(target)
    best = None
    for start in range(n):
        total = 0
        node = start
        for _ in range(n):
            total += weight[node]
            node = target[node]
            if node == start:
                if best is None or total > best:
                    best = total
                break
    return best
