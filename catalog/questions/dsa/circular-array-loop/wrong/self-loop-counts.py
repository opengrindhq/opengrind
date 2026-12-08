def circular_array_loop(nums: list[int]) -> bool:
    # Wrong on purpose: a walk that jumps onto its own index is counted as a loop.
    n = len(nums)
    owner = [-1] * n
    for start in range(n):
        if owner[start] != -1:
            continue
        forward = nums[start] > 0
        cur = start
        while True:
            if owner[cur] == start:
                return True
            if owner[cur] != -1 or (nums[cur] > 0) != forward:
                break
            owner[cur] = start
            nxt = (cur + nums[cur]) % n
            if nxt == cur:
                return True
            cur = nxt
    return False
