def find132pattern(nums: list[int]) -> bool:
    best_two = float("-inf")  # largest middle candidate popped so far
    stack: list[int] = []
    for value in reversed(nums):
        if value < best_two:
            return True
        while stack and stack[-1] < value:
            best_two = stack.pop()
        stack.append(value)
    return False
