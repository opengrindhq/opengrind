def subarrays_div_by_k(nums, k):
    seen = [0] * k  # the empty running total is never counted
    remainder = 0
    count = 0
    for x in nums:
        remainder = (remainder + x) % k
        count += seen[remainder]
        seen[remainder] += 1
    return count
