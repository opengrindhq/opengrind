def minimum_operations(nums, start, goal):
    steps = {start: 0}
    queue = [start]
    for x in queue:
        steps_here = steps[x]
        next_steps = steps_here + 1
        for num in nums:
            moves = (x + num, x - num, x ^ num)
            for y in moves:
                # The goal is checked before the range: the last step may land outside 0 to 1000.
                if y == goal:
                    return next_steps
                if 0 <= y <= 1000 and y not in steps:
                    steps[y] = next_steps
                    queue.append(y)
    return -1
