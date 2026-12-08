def check_possibility(nums: list[int]) -> bool:
    # Wrong on purpose: always lowers the left value of the one drop, and never raises the right one.
    drops = [i for i in range(len(nums) - 1) if nums[i] > nums[i + 1]]
    if len(drops) > 1:
        return False
    if not drops:
        return True
    i = drops[0]
    return i == 0 or nums[i - 1] <= nums[i + 1]
