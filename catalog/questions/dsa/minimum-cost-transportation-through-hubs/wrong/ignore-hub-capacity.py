def min_transport_cost(supply, demand, hub_capacity, to_hub, from_hub):
    # Wrong on purpose: hubs are treated as unlimited, so each destination takes the cheapest route.
    left = list(supply)
    total = 0
    for k, need in enumerate(demand):
        routes = sorted((to_hub[i][j] + from_hub[j][k], i) for i in range(len(supply)) for j in range(len(hub_capacity)))
        for cost, i in routes:
            if need == 0:
                break
            take = min(need, left[i])
            left[i] -= take
            need -= take
            total += take * cost
        if need > 0:
            return -1
    return total
