def number_of_subarrays(nums: list[int], k: int) -> int:
    seen = [0] * (len(nums) + 1)
    seen[0] = 1
    odd = 0
    count = 0
    for x in nums:
        odd += x % 2
        if odd >= k:
            count += seen[odd - k]
        seen[odd] += 1
    return count
