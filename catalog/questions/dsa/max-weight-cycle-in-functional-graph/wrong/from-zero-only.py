# Wrong on purpose: only the cycle reached from node 0 is considered.
def max_cycle_weight(target: list[int], weight: list[int]) -> int:
    seen = set()
    node = 0
    while node not in seen:
        seen.add(node)
        node = target[node]
    start = node
    total = 0
    while True:
        total += weight[node]
        node = target[node]
        if node == start:
            break
    return total
