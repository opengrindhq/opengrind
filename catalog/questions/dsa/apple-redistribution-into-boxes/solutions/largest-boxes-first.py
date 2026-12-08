def minimum_boxes(apple: list[int], capacity: list[int]) -> int:
    need = sum(apple)
    held = 0
    count = 0
    for size in sorted(capacity, reverse=True):
        if held >= need:
            break
        held += size
        count += 1
    return count
