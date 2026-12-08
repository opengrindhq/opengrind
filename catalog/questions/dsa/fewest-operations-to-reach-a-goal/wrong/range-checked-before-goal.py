def minimum_operations(nums, start, goal):
    # Wrong on purpose: only values inside 0 to 1000 are looked at, so a goal outside that range is never found.
    steps = [-1] * 1001
    steps[start] = 0
    queue = [start]
    for x in queue:
        for num in nums:
            for y in (x + num, x - num, x ^ num):
                if 0 <= y <= 1000 and steps[y] == -1:
                    if y == goal:
                        return steps[x] + 1
                    steps[y] = steps[x] + 1
                    queue.append(y)
    return -1
