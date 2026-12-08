def xor_beauty(nums: list[int]) -> int:
    n = len(nums)
    answer = 0
    for i in range(n):
        for j in range(n):
            for k in range(n):
                answer ^= (nums[i] | nums[j]) & nums[k]
    return answer
