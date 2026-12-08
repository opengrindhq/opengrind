def shortest_subarray(nums: list[int], k: int) -> int:
    # Wrong on purpose: each end is paired only with the smallest running total before it.
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = -1
    low = 0  # index of the smallest running total seen so far
    for j in range(1, len(prefix)):
        if prefix[j - 1] < prefix[low]:
            low = j - 1
        if prefix[j] - prefix[low] >= k:
            length = j - low
            if best == -1 or length < best:
                best = length
    return best
