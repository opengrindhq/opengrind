def special_array(nums: list[int]) -> int:
    n = len(nums)
    buckets = [0] * (n + 1)
    for v in nums:
        bucket = min(v, n)  # x never goes above n, so a larger value can share the last bucket
        buckets[bucket] += 1
    reached = 0  # values at least x
    for x in range(n, -1, -1):
        reached += buckets[x]
        if reached == x:
            return x
    return -1
