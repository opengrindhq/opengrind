def minimum_operations(nums, start, goal):
    steps = [-1] * 1001
    steps[start] = 0
    queue = [start]
    for x in queue:
        for num in nums:
            for y in (x + num, x - num, x ^ num):
                # The goal is checked before the range: the last step may land outside 0 to 1000.
                if y == goal:
                    return steps[x] + 1
                if 0 <= y <= 1000 and steps[y] == -1:
                    steps[y] = steps[x] + 1
                    queue.append(y)
    return -1
