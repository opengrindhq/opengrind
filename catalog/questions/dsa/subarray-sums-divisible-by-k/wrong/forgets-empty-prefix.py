def subarrays_div_by_k(nums, k):
    counts = [0] * k  # the empty running total is never counted
    remainder = 0
    total = 0
    for x in nums:
        remainder = (remainder + x) % k
        total += counts[remainder]
        counts[remainder] += 1
    return total
