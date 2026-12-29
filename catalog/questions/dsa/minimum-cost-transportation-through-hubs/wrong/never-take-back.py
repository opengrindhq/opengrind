def min_transport_cost(supply, demand, hub_capacity, to_hub, from_hub):
    # Wrong on purpose: takes the cheapest route first, and a unit once sent is never moved.
    supply_left, room_left, demand_left = list(supply), list(hub_capacity), list(demand)
    routes = sorted((to_hub[i][j] + from_hub[j][k], i, j, k) for i in range(len(supply)) for j in range(len(hub_capacity)) for k in range(len(demand)))
    total = 0
    for price, i, j, k in routes:
        push = min(supply_left[i], room_left[j], demand_left[k])
        supply_left[i] -= push
        room_left[j] -= push
        demand_left[k] -= push
        total += push * price
    return total if sum(demand_left) == 0 else -1
