def next_greater_frequency(nums: list[int]) -> list[int]:
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    n = len(nums)
    result = []
    for i in range(n):
        answer = -1
        for j in range(i + 1, n):
            if freq[nums[j]] > freq[nums[i]]:
                answer = nums[j]
                break
        result.append(answer)
    return result
