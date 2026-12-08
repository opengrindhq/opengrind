def min_connect_cost(servers: list[int]) -> int:
    # Neighbour gaps in sorted order add up to the largest value minus the smallest.
    return max(servers) - min(servers)
