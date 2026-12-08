def circular_array_loop(nums: list[int]) -> bool:
    n = len(nums)
    # The start of the walk that reached each index first, or -1 if no walk has.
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
                break
            cur = nxt
    return False
