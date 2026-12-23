def circular_array_loop(nums: list[int]) -> bool:
    n = len(nums)
    for start in range(n):
        forward = nums[start] > 0
        nxt = start
        for step in range(1, n + 1):
            cur = nxt
            if (nums[cur] > 0) != forward:
                break
            nxt = (cur + nums[cur]) % n
            if nxt == cur:
                break
            if nxt == start:
                return True
    return False
