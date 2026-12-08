def min_operations_max_profit(customers: list[int], boarding_cost: int, running_cost: int) -> int:
    # Wrong on purpose: turns after the last arrival are never scored.
    waiting = 0
    boarded = 0
    best_profit = 0
    best_turns = -1
    for turn, arrivals in enumerate(customers, 1):
        waiting += arrivals
        boarding = min(4, waiting)
        waiting -= boarding
        boarded += boarding
        profit = boarded * boarding_cost - turn * running_cost
        if profit > best_profit:
            best_profit = profit
            best_turns = turn
    return best_turns
