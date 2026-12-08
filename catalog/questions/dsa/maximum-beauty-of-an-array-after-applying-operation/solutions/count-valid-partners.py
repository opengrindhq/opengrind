def maximum_beauty(nums: list[int], k: int) -> int:
    nums.sort()
    n = len(nums)
    max_len = 0
    span = 2 * k
    for i in range(n):
        count = 0
        for j in range(i, n):
            if nums[j] - nums[i] <= span:
                count += 1
            else:
                break
        if count > max_len:
            max_len = count
    return max_len
