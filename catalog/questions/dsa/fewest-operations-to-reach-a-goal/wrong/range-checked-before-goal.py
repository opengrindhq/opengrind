def minimum_operations(nums, start, goal):
    # Wrong on purpose: only values inside 0 to 1000 are looked at, so a goal outside that range is never found.
    steps = {start: 0}
    queue = [start]
    for x in queue:
        for num in nums:
            moves = (x + num, x - num, x ^ num)
            for y in moves:
                if 0 <= y <= 1000 and y not in steps:
                    if y == goal:
                        return steps[x] + 1
                    steps[y] = steps[x] + 1
                    queue.append(y)
    return -1
