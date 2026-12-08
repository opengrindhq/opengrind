def min_connect_cost(servers: list[int]) -> int:
    ordered = sorted(servers)
    return sum(ordered[i + 1] - ordered[i] for i in range(len(ordered) - 1))
