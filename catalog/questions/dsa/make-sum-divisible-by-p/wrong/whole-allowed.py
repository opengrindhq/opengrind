def min_subarray(nums: list[int], p: int) -> int:
    # Wrong on purpose: the search is allowed to remove the whole list.
    n = len(nums)
    total = sum(nums) % p
    if total == 0:
        return 0
    last_seen = {0: 0}
    running = 0
    best = -1
    for j in range(1, n + 1):
        running = (running + nums[j - 1]) % p
        wanted = (running - total) % p
        if wanted in last_seen:
            length = j - last_seen[wanted]
            if best == -1 or length < best:
                best = length
        last_seen[running] = j
    return best
