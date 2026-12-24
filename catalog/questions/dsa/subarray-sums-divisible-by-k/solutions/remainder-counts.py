def subarrays_div_by_k(nums, k):
    seen = [0] * k  # seen[r]: how many running totals so far left remainder r
    seen[0] = 1  # the empty running total, before the first number
    remainder = 0
    count = 0
    for x in nums:
        carried = remainder + x
        remainder = carried % k  # Python's % is never negative here
        found = seen[remainder]
        count += found
        seen[remainder] += 1
    return count
