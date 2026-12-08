from collections import deque


def maximum_robots(charge_times: list[int], running_costs: list[int], budget: int) -> int:
    # Charge times still in the window, largest first; the front is the window's largest charge.
    charges = deque()
    left = 0
    running_sum = 0
    best = 0
    for right in range(len(charge_times)):
        while charges and charges[-1] < charge_times[right]:
            charges.pop()
        charges.append(charge_times[right])
        running_sum += running_costs[right]
        while charges and charges[0] + (right - left + 1) * running_sum > budget:
            if charge_times[left] == charges[0]:
                charges.popleft()
            running_sum -= running_costs[left]
            left += 1
        best = max(best, right - left + 1)
    return best
