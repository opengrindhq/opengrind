def beautiful_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: the empty starting value is never in the map, so runs from the first entry are missed.
    seen = {}
    running = 0
    count = 0
    for x in nums:
        running ^= x
        count += seen.get(running, 0)
        seen[running] = seen.get(running, 0) + 1
    return count
