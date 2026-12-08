def can_three_parts_equal_sum(arr: list[int]) -> bool:
    total = sum(arr)
    if total % 3:
        return False
    target = total // 3
    running = 0
    cuts = 0
    # The last element is never a cut: the third part must be non-empty.
    for x in arr[:-1]:
        running += x
        if running == target:
            cuts += 1
            running = 0
    return cuts >= 2
