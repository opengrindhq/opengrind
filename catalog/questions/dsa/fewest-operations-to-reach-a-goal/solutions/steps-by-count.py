def minimum_operations(nums, start, goal):
    values = [start]
    # A shortest route starts a step from each value at most once, so 1001 rounds are enough.
    for count in range(1, 1002):
        landed = []
        seen_this_round = set()
        for x in values:
            for num in nums:
                moves = (x + num, x - num, x ^ num)
                for y in moves:
                    if y == goal:
                        return count
                    if 0 <= y <= 1000 and y not in seen_this_round:
                        seen_this_round.add(y)
                        landed.append(y)
        values = landed
    return -1
