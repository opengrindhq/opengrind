def min_connect_cost(servers: list[int]) -> int:
    ordered = sorted(servers)
    total = 0
    for i in range(1, len(ordered)):
        left, right = ordered[i - 1], ordered[i]
        gap = right - left  # one link must cross from left to right
        total += gap
    return total
