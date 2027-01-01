def minimum_boxes(apple: list[int], capacity: list[int]) -> int:
    need = sum(apple)
    boxes = sorted(capacity, reverse=True)
    held = 0
    count = 0
    for size in boxes:
        if held >= need:
            break
        held += size
        count += 1
    return count
