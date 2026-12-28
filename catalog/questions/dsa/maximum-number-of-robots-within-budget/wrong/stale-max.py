def maximum_robots(charge_times: list[int], running_costs: list[int], budget: int) -> int:
    # Wrong on purpose: the largest charge only ever grows, so a robot that has left the block still counts.
    best = 0
    left = 0
    running_sum = 0
    top_charge = 0
    for right in range(len(charge_times)):
        top_charge = max(top_charge, charge_times[right])
        running_sum += running_costs[right]
        while left <= right and top_charge + (right - left + 1) * running_sum > budget:
            running_sum -= running_costs[left]
            left += 1
        best = max(best, right - left + 1)
    return best
