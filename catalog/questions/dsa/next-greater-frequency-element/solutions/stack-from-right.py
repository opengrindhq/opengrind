def next_greater_frequency(nums: list[int]) -> list[int]:
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    counts = [freq[x] for x in nums]  # how often the value at each position appears
    n = len(nums)
    result = [-1] * n
    stack = []  # positions that can still be an answer, the nearest on top
    for i in range(n - 1, -1, -1):
        while stack and counts[stack[-1]] <= counts[i]:
            stack.pop()  # position i is nearer to everyone on the left, and at least as high
        if stack:
            j = stack[-1]
            result[i] = nums[j]
        stack.append(i)
    return result
