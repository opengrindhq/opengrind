def find_duplicate(nums: list[int]) -> int:
    # Wrong on purpose: stops at the first meeting point instead of walking back to the loop's entrance.
    slow = fast = 0
    while True:
        slow = nums[slow]
        fast = nums[nums[fast]]
        if slow == fast:
            return slow
