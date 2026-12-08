def count_subarrays_with_gcd(nums, k):
    total = 0
    for i in range(len(nums)):
        for j in range(i, len(nums)):
            if all(x % k == 0 for x in nums[i:j + 1]):
                total += 1
    return total
