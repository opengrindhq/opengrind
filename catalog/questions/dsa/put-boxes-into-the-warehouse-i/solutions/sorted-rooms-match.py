def max_boxes(boxes: list[int], warehouse: list[int]) -> int:
    # A room can only take a box that is no taller than every room from the mouth up to it.
    caps = []
    low = warehouse[0]
    for height in warehouse:
        low = min(low, height)
        caps.append(low)
    caps.sort()
    boxes = sorted(boxes)
    placed = 0
    for cap in caps:
        if placed < len(boxes):
            box = boxes[placed]  # the smallest box left
            if box <= cap:
                placed += 1
    return placed
