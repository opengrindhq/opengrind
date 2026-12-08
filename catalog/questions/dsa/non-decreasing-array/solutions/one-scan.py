def check_possibility(nums: list[int]) -> bool:
    changed = False
    for i in range(len(nums) - 1):
        if nums[i] <= nums[i + 1]:
            continue
        if changed:
            return False
        changed = True
        # Lowering nums[i] clashes with nums[i - 1] when that value is bigger than nums[i + 1].
        if i > 0 and nums[i - 1] > nums[i + 1]:
            # So nums[i + 1] is raised to nums[i], and the pair after it must still be in order.
            if i + 2 < len(nums) and nums[i + 2] < nums[i]:
                return False
    return True
