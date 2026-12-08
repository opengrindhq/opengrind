def xor_beauty(nums: list[int]) -> int:
    # Wrong on purpose: only triples whose indices strictly increase.
    n = len(nums)
    answer = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                answer ^= (nums[i] | nums[j]) & nums[k]
    return answer
