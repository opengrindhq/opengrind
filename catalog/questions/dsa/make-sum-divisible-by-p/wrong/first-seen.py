def min_subarray(nums: list[int], p: int) -> int:
    # Wrong on purpose: remembers only the first position where each running remainder appears.
    n = len(nums)
    total = sum(nums)
    extra = total % p
    if extra == 0:
        return 0
    first_seen = {0: 0}
    running = 0
    best = n
    for j in range(1, n + 1):
        x = nums[j - 1]
        running = (running + x) % p
        wanted = (running - extra) % p
        start = first_seen.get(wanted, -1)
        if start >= 0:
            length = j - start
            if length < n:
                best = min(best, length)
        first_seen.setdefault(running, j)
    return best if best < n else -1
