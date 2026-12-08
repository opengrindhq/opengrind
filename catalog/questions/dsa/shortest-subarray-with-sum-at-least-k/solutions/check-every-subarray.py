def shortest_subarray(nums: list[int], k: int) -> int:
    best = -1
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]
            length = end - start + 1
            if total >= k and (best == -1 or length < best):
                best = length
    return best
