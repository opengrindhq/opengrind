def special_array(nums: list[int]) -> int:
    n = len(nums)
    # Tally each value, folding anything above n into the last slot: x never goes above n.
    bucket = [0] * (n + 1)
    for v in nums:
        bucket[min(v, n)] += 1
    at_least = 0
    # Walk x down from n, keeping a running count of values at least x.
    for x in range(n, -1, -1):
        at_least += bucket[x]
        if at_least == x:
            return x
    return -1
