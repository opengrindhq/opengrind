def beautiful_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: a set forgets how many times a value came up, so runs that end at the same entry count as one.
    seen = {0}
    running = 0
    count = 0
    for x in nums:
        running ^= x
        if running in seen:
            count += 1
        seen.add(running)
    return count
