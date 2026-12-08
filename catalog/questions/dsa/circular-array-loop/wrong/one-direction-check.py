def circular_array_loop(nums: list[int]) -> bool:
    # Wrong on purpose: the direction is checked only where a walk starts, not at each step.
    n = len(nums)
    owner = [-1] * n
    for start in range(n):
        if owner[start] != -1:
            continue
        cur = start
        while True:
            if owner[cur] == start:
                return True
            if owner[cur] != -1:
                break
            owner[cur] = start
            nxt = (cur + nums[cur]) % n
            if nxt == cur:
                break
            cur = nxt
    return False
