def can_three_parts_equal_sum(arr: list[int]) -> bool:
    total = sum(arr)
    if total % 3:
        return False
    target = total // 3
    running = 0
    cuts = 0
    # The last element is never a cut: the third part must be non-empty.
    for i in range(len(arr) - 1):
        part_sum = running + arr[i]
        if part_sum == target:
            cuts += 1
            running = 0  # the next part starts empty
        else:
            running = part_sum
    return cuts >= 2
