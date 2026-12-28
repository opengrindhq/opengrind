def number_of_subarrays(nums: list[int]) -> int:
    total = 0
    # Each entry is [value, copies]. Values fall from bottom to top. copies counts the positions so far
    # that hold the value and have nothing bigger after them.
    stack = []
    for x in nums:
        while stack and stack[-1][0] < x:
            popped = stack.pop()[0]  # x blocks every copy of this value for good
        pairs = 0
        if stack and stack[-1][0] == x:
            pairs = stack[-1][1]
            stack[-1][1] += 1
        else:
            stack.append([x, 1])
        added = pairs + 1  # one subarray for each earlier copy, and the element alone
        total += added
    return total
