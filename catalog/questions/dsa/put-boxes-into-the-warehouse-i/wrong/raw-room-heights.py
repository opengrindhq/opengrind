def max_boxes(boxes: list[int], warehouse: list[int]) -> int:
    # Wrong on purpose: uses each room's own height and ignores the shorter rooms in front of it.
    rooms = sorted(warehouse)
    boxes = sorted(boxes)
    placed = 0
    for cap in rooms:
        if placed < len(boxes) and boxes[placed] <= cap:
            placed += 1
    return placed
