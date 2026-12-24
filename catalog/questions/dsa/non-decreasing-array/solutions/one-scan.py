def check_possibility(nums: list[int]) -> bool:
    changed = False
    n = len(nums)
    for i in range(n - 1):
        left, right = nums[i], nums[i + 1]
        if left <= right:
            continue
        if changed:
            return False
        changed = True
        # At an end of the list there is no neighbour, so nothing blocks that change.
        before = nums[i - 1] if i > 0 else right
        after = nums[i + 2] if i + 2 < n else left
        can_lower = before <= right
        can_raise = after >= left
        if not can_lower and not can_raise:
            return False
    return True
