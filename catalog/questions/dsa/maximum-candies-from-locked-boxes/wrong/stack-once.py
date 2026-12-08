def max_candies(status: list[int], candies: list[int], keys: list[list[int]],
                contained_boxes: list[list[int]], initial_boxes: list[int]) -> int:
    # Wrong on purpose: a box is only checked when it is first found, so a key that arrives later never reopens it.
    n = len(status)
    has_key = [False] * n
    opened = [False] * n
    total = 0
    stack = [box for box in initial_boxes if status[box] == 1]
    while stack:
        box = stack.pop()
        if opened[box]:
            continue
        opened[box] = True
        total += candies[box]
        for key in keys[box]:
            has_key[key] = True
        for inner in contained_boxes[box]:
            if status[inner] == 1 or has_key[inner]:
                stack.append(inner)
    return total
