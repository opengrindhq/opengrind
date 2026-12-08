def max_increasing_subarrays(nums: list[int]) -> int:
    n = len(nums)
    # ending[i]: length of the strictly increasing run that ends at position i.
    ending = [1] * n
    for i in range(1, n):
        if nums[i - 1] < nums[i]:
            ending[i] = ending[i - 1] + 1
    # starting[i]: length of the strictly increasing run that starts at position i.
    starting = [1] * n
    for i in range(n - 2, -1, -1):
        if nums[i] < nums[i + 1]:
            starting[i] = starting[i + 1] + 1
    # A cut between j - 1 and j allows k up to the smaller of the two runs on either side.
    return max(min(ending[j - 1], starting[j]) for j in range(1, n))
