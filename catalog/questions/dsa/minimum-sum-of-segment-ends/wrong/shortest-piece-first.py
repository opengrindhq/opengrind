def min_segment_end_sum(nums: list[int], targets: list[int]) -> int:
    # Wrong on purpose: every piece but the last closes as soon as its AND reaches its target.
    total = 0
    start = 0
    for t in targets[:-1]:
        acc = None
        end = start
        while end < len(nums):
            acc = nums[end] if acc is None else acc & nums[end]
            if acc == t:
                break
            end += 1
        else:
            return -1
        total += nums[end]
        start = end + 1
    rest = nums[start:]
    if not rest:
        return -1
    acc = rest[0]
    for x in rest[1:]:
        acc &= x
    if acc != targets[-1]:
        return -1
    return total + rest[-1]
