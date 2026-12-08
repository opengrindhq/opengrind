def can_three_parts_equal_sum(arr: list[int]) -> bool:
    # Wrong on purpose: look for a third and two thirds anywhere, without checking their order.
    total = sum(arr)
    if total % 3:
        return False
    target = total // 3
    running = 0
    saw_third = saw_two_thirds = False
    for x in arr[:-1]:
        running += x
        if running == target:
            saw_third = True
        if running == 2 * target:
            saw_two_thirds = True
    return saw_third and saw_two_thirds
