def subarrays_div_by_k(nums, k):
    counts = [0] * k
    counts[0] = 1  # the empty running total, before the first number
    remainder = 0
    total = 0
    for x in nums:
        remainder = (remainder + x) % k  # Python's % is never negative
        total += counts[remainder]
        counts[remainder] += 1
    return total
