from collections import deque


def maximum_robots(charge_times: list[int], running_costs: list[int], budget: int) -> int:
    # Charges that can still be the window's largest, largest first. Equal charges all stay.
    charges = deque()
    left = 0
    running_sum = 0
    best = 0
    for right, charge in enumerate(charge_times):
        while charges and charges[-1] < charge:
            charges.pop()  # smaller than charge, and its robot leaves sooner
        charges.append(charge)
        running_sum += running_costs[right]
        length = right - left + 1
        top = charges[0]
        cost = top + length * running_sum
        while cost > budget:
            if charge_times[left] == top:
                charges.popleft()  # the largest charge leaves with its robot
            running_sum -= running_costs[left]
            left += 1
            length -= 1
            top = charges[0] if charges else 0  # an empty window costs nothing
            cost = top + length * running_sum
        best = max(best, length)
    return best
