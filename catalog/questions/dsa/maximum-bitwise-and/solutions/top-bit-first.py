def maximum_bitwise_and(nums: list[int]) -> int:
    answer = 0
    for bit in range(29, -1, -1):
        candidate = answer | (1 << bit)
        if sum(1 for x in nums if (x & candidate) == candidate) >= 2:
            answer = candidate
    return answer
