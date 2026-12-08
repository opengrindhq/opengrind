def min_operations(n: int) -> int:
    boxes = [2 * i + 1 for i in range(n)]
    moves = 0
    while max(boxes) != min(boxes):
        top = boxes.index(max(boxes))
        bottom = boxes.index(min(boxes))
        boxes[top] -= 1
        boxes[bottom] += 1
        moves += 1
    return moves
