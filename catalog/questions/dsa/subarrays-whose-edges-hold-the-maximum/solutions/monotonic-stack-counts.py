def number_of_subarrays(nums: list[int]) -> int:
    total = 0
    # Each entry is [value, copies]: the stack values fall from bottom to top, and copies counts the earlier
    # positions with that value that still see the current position with nothing bigger in between.
    stack = []
    for x in nums:
        while stack and stack[-1][0] < x:
            stack.pop()
        if stack and stack[-1][0] == x:
            total += stack[-1][1]
            stack[-1][1] += 1
        else:
            stack.append([x, 1])
        # The element alone is always a subarray that counts.
        total += 1
    return total
