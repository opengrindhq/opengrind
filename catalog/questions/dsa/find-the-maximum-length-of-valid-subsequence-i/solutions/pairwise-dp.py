def maximum_length(nums: list[int]) -> int:
    n = len(nums)
    # ends[i][p]: the longest good list that ends at position i, with every pair sum of parity p.
    ends = [[0, 0] for _ in range(n)]
    for i in range(n):
        for j in range(i):
            p = (nums[j] + nums[i]) % 2
            # A list that is just nums[j] (length 1) can be extended by nums[i].
            ends[i][p] = max(ends[i][p], max(ends[j][p], 1) + 1)
    return max(max(row) for row in ends)
