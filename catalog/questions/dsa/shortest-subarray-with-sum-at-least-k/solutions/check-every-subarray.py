def shortest_subarray(nums: list[int], k: int) -> int:
    best = -1
    for start in range(len(nums)):
        total = 0
        # The length of the shortest run from this start that reaches k. 0 means none has.
        length = 0
        for end in range(start, len(nums)):
            total += nums[end]
            if total >= k and length == 0:
                length = end - start + 1
        if length > 0 and (best == -1 or length < best):
            best = length
    return best
