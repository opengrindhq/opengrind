def min_subarray(nums: list[int], p: int) -> int:
    n = len(nums)
    total = sum(nums) % p
    if total == 0:
        return 0
    last_seen = {0: 0}
    running = 0
    best = n
    for j in range(1, n + 1):
        running = (running + nums[j - 1]) % p
        # Removing the run after position i and up to position j leaves a multiple of p exactly when
        # the running remainder at i is (running - total) mod p.
        wanted = (running - total) % p
        if wanted in last_seen and j - last_seen[wanted] < n:
            best = min(best, j - last_seen[wanted])
        last_seen[running] = j
    return best if best < n else -1
