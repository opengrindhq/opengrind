def find132pattern(nums: list[int]) -> bool:
    middle = float("-inf")  # the largest value popped so far; a bigger one stands on its left
    stack: list[int] = []  # values with no bigger one on their left yet, smallest on top
    for i in range(len(nums) - 1, -1, -1):
        value = nums[i]
        if value < middle:
            return True
        while stack and stack[-1] < value:
            middle = stack.pop()
        stack.append(value)
    return False
