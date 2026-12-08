def circular_array_loop(nums: list[int]) -> bool:
    n = len(nums)
    for start in range(n):
        forward = nums[start] > 0
        cur = start
        for _ in range(n):
            if (nums[cur] > 0) != forward:
                break
            nxt = (cur + nums[cur]) % n
            if nxt == cur:
                break
            if nxt == start:
                return True
            cur = nxt
    return False
