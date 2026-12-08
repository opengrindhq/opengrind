def min_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: the new number joins the back of the queue instead of its sorted place.
    queue = sorted(nums)
    head = 0
    ops = 0
    while queue[head] < k:
        x, y = queue[head], queue[head + 1]
        head += 2
        queue.append(2 * x + y)
        ops += 1
    return ops
