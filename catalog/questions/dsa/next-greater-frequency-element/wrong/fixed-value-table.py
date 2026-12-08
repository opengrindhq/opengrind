def next_greater_frequency(nums: list[int]) -> list[int]:
    # Wrong on purpose: the count table assumes every value is under 1000.
    freq = [0] * 1001
    for x in nums:
        freq[x] += 1
    n = len(nums)
    result = [-1] * n
    stack = []
    for i in range(n - 1, -1, -1):
        count = freq[nums[i]]
        while stack and freq[nums[stack[-1]]] <= count:
            stack.pop()
        if stack:
            result[i] = nums[stack[-1]]
        stack.append(i)
    return result
