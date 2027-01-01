def count_subarrays(nums: list[int], k: int) -> int:
    n = len(nums)
    pos = nums.index(k)
    # Each value above k counts +1, each below k counts -1, and k itself counts 0.
    # balance[i] is the total of the first i signs.
    balance = [0] * (n + 1)
    total = 0
    for i in range(n):
        sign = 0
        if nums[i] > k:
            sign = 1
        elif nums[i] < k:
            sign = -1
        total += sign
        balance[i + 1] = total
    # A subarray that holds k starts at or before pos. Count the totals just before those starts.
    starts = {}
    for left in range(pos + 1):
        before = balance[left]
        times = starts.get(before, 0) + 1
        starts[before] = times
    # k is the median exactly when the signs inside add up to 0 or 1, so the total before is now or now - 1.
    count = 0
    for right in range(pos, n):
        now = balance[right + 1]
        less = now - 1
        zeros = starts.get(now, 0)
        ones = starts.get(less, 0)
        count += zeros + ones
    return count
