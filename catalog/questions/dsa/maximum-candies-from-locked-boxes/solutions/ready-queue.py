def max_candies(status: list[int], candies: list[int], keys: list[list[int]],
                contained_boxes: list[list[int]], initial_boxes: list[int]) -> int:
    n = len(status)
    has_box = [False] * n
    has_key = [False] * n
    queued = [False] * n
    queue: list[int] = []
    for box in initial_boxes:
        has_box[box] = True
        if status[box] == 1 and not queued[box]:
            queued[box] = True
            queue.append(box)
    total = 0
    head = 0
    while head < len(queue):
        box = queue[head]
        head += 1
        total += candies[box]
        for key in keys[box]:
            has_key[key] = True
            if has_box[key] and not queued[key]:
                queued[key] = True
                queue.append(key)
        for inner in contained_boxes[box]:
            has_box[inner] = True
            if (status[inner] == 1 or has_key[inner]) and not queued[inner]:
                queued[inner] = True
                queue.append(inner)
    return total
