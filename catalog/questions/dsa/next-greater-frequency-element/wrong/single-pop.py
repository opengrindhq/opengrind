def next_greater_frequency(nums: list[int]) -> list[int]:
    # Wrong on purpose: pops only one candidate per position, so the one beneath it is not checked.
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    n = len(nums)
    result = [-1] * n
    stack = []
    for i in range(n - 1, -1, -1):
        count = freq[nums[i]]
        if stack and freq[nums[stack[-1]]] <= count:
            stack.pop()
        if stack:
            result[i] = nums[stack[-1]]
        stack.append(i)
    return result
