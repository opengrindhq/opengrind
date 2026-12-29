def closest_cost(base_costs: list[int], topping_costs: list[int], target: int) -> int:
    # The closest single base is d away from target. A topping sum past target + d makes a
    # dessert strictly worse than that base, so the table stops there.
    d = min(abs(base - target) for base in base_costs)
    cap = target + d
    reach = [False] * (cap + 1)  # reach[x]: the toppings so far can add up to exactly x
    reach[0] = True
    for i in range(len(topping_costs)):
        cost = topping_costs[i]
        after = [False] * (cap + 1)
        for x in range(cap + 1):
            if not reach[x]:
                continue
            for count in range(3):
                y = x + count * cost
                if y <= cap:
                    after[y] = True
        reach = after
    best = base_costs[0]
    for base in base_costs:
        for x in range(cap + 1):
            if not reach[x]:
                continue
            total = base + x
            best_gap = abs(best - target)
            gap = abs(total - target)
            # Closest to target first; on a tie, the lower total.
            if gap < best_gap or (gap == best_gap and total < best):
                best = total
    return best
