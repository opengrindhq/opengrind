def find_duplicate(nums: list[int]) -> int:
    # Each position points to the position named by its value. Two positions share a target,
    # so the walk from 0 enters a loop whose entrance is the repeated value.
    slow = fast = 0
    while True:
        slow = nums[slow]
        fast = nums[nums[fast]]
        if slow == fast:
            break
    slow = 0
    while slow != fast:
        slow = nums[slow]
        fast = nums[fast]
    return slow
