def min_operations_max_profit(customers: list[int], boarding_cost: int, running_cost: int) -> int:
    waiting = 0
    boarded = 0
    turns = 0
    best_profit = 0
    best_turns = -1
    i = 0
    while i < len(customers) or waiting > 0:
        if i < len(customers):
            waiting += customers[i]
        i += 1
        boarding = min(4, waiting)
        waiting -= boarding
        boarded += boarding
        turns += 1
        profit = boarded * boarding_cost - turns * running_cost
        if profit > best_profit:
            best_profit = profit
            best_turns = turns
    return best_turns
