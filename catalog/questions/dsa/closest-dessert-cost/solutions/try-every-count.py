def closest_cost(base_costs: list[int], topping_costs: list[int], target: int) -> int:
    best = base_costs[0]

    def choose(i, total):
        nonlocal best
        if i == len(topping_costs) or total >= target:
            # Every topping is decided, or the target is reached and more toppings only move away from it.
            best_gap = abs(best - target)
            gap = abs(total - target)
            # Closest to target first; on a tie, the lower total.
            if gap < best_gap or (gap == best_gap and total < best):
                best = total
            return
        cost = topping_costs[i]
        for count in range(3):
            choose(i + 1, total + count * cost)

    for base in base_costs:
        choose(0, base)
    return best
