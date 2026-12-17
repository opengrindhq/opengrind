def max_sub_array(nums: list[int]) -> int:
    n = len(nums)
    current = nums[0]  # the best total of a run that ends at number i
    best = nums[0]
    for i in range(1, n):
        # A run that ends here either extends the best run before it or starts fresh at this number.
        extended = current + nums[i]
        current = max(nums[i], extended)
        best = max(best, current)
    return best
