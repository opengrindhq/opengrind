def beautiful_subarrays(nums: list[int]) -> int:
    seen = {0: 1}
    running = 0
    count = 0
    for x in nums:
        running ^= x
        count += seen.get(running, 0)
        seen[running] = seen.get(running, 0) + 1
    return count
