def min_connect_cost(servers: list[int]) -> int:
    # Wrong on purpose: chain the servers in the order they were given, without sorting.
    total = 0
    for i in range(1, len(servers)):
        prev, cur = servers[i - 1], servers[i]
        cost = abs(cur - prev)
        total += cost
    return total
