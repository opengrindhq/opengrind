def find_unpaired(nums: list[int], k: int) -> int:
    n = len(nums)
    for i in range(n):
        partner = nums[i] ^ k
        j = 0
        while j < n and nums[j] != partner:
            j += 1
        if j == n:
            return nums[i]
    return -1
