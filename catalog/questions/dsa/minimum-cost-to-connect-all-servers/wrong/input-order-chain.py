def min_connect_cost(servers: list[int]) -> int:
    # Wrong on purpose: chain the servers in the order they were given, without sorting.
    return sum(abs(servers[i + 1] - servers[i]) for i in range(len(servers) - 1))
