def next_greater_frequency(nums: list[int]) -> list[int]:
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    counts = [freq[x] for x in nums]  # how often the value at each position appears
    n = len(nums)
    result = []
    for i in range(n):
        answer = -1
        for j in range(i + 1, n):
            if counts[j] > counts[i]:
                answer = nums[j]
                break
        result.append(answer)
    return result
