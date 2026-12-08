def minimum_boxes(apple: list[int], capacity: list[int]) -> int:
    # Wrong on purpose: takes the smallest boxes first.
    need = sum(apple)
    held = 0
    count = 0
    for size in sorted(capacity):
        if held >= need:
            break
        held += size
        count += 1
    return count
