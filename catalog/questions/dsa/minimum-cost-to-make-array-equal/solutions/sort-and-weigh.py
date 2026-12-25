def min_cost(nums, cost):
    pairs = sorted(zip(nums, cost))
    total = sum(cost)
    running = 0
    target = pairs[0][0]
    for value, weight in pairs:
        running += weight  # the prices at or below this value
        above = total - running  # the prices above it
        # One step up would cost `running` more and save `above`.
        if running >= above:
            target = value
            break
    answer = 0
    for value, weight in pairs:
        distance = abs(value - target)
        piece = weight * distance
        answer += piece
    return answer
