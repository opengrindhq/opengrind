def max_candies(status: list[int], candies: list[int], keys: list[list[int]],
                contained_boxes: list[list[int]], initial_boxes: list[int]) -> int:
    n = len(status)
    has_box = [False] * n
    has_key = [False] * n
    opened = [False] * n
    for box in initial_boxes:
        has_box[box] = True
    total = 0
    moved = True
    while moved:
        newly = []  # the boxes this sweep opens
        for box in range(n):
            if has_box[box] and not opened[box] and (status[box] == 1 or has_key[box]):
                opened[box] = True
                newly.append(box)
                total += candies[box]
                for key in keys[box]:
                    has_key[key] = True
                for inner in contained_boxes[box]:
                    has_box[inner] = True
        moved = len(newly) > 0  # a sweep that opens nothing means no later sweep can either
    return total
