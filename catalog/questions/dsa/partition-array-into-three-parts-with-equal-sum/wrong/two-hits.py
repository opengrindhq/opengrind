def can_three_parts_equal_sum(arr: list[int]) -> bool:
    # Wrong on purpose: count running sums equal to a third of the total, and stop at two.
    total = sum(arr)
    if total % 3:
        return False
    target = total // 3
    running = 0
    hits = 0
    for x in arr[:-1]:
        running += x
        if running == target:
            hits += 1
    return hits >= 2
