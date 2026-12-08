def min_subarray(nums: list[int], p: int) -> int:
    # Wrong on purpose: remembers only the first position where each running remainder appears.
    n = len(nums)
    total = sum(nums) % p
    if total == 0:
        return 0
    first_seen = {0: 0}
    running = 0
    best = -1
    for j in range(1, n + 1):
        running = (running + nums[j - 1]) % p
        wanted = (running - total) % p
        if wanted in first_seen and j - first_seen[wanted] < n:
            length = j - first_seen[wanted]
            if best == -1 or length < best:
                best = length
        first_seen.setdefault(running, j)
    return best
