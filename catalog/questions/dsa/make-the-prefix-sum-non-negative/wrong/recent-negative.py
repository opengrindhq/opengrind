def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: moves the most recent negative, not the most negative.
    stack = []
    total = 0
    count = 0
    for x in nums:
        total += x
        if x < 0:
            stack.append(x)
        while total < 0:
            newest = stack.pop()
            total -= newest
            count += 1
    return count
