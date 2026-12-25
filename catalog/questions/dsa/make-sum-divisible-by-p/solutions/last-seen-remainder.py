def min_subarray(nums: list[int], p: int) -> int:
    n = len(nums)
    total = sum(nums)
    extra = total % p  # how far the total is past a multiple of p
    if extra == 0:
        return 0
    last_seen = {0: 0}  # remainder -> the latest position a run can start at with that remainder before it
    running = 0
    best = n
    for j in range(1, n + 1):
        x = nums[j - 1]
        running = (running + x) % p
        # The run from start up to x is `extra` past a multiple of p exactly when the
        # remainder before start is (running - extra) mod p.
        wanted = (running - extra) % p  # Python's % is never negative here
        start = last_seen.get(wanted, -1)
        if start >= 0:
            length = j - start
            if length < n:
                best = min(best, length)
        last_seen[running] = j
    return best if best < n else -1
