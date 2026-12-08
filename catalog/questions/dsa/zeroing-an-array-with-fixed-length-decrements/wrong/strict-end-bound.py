def check_array(nums: list[int], k: int) -> bool:
    # Wrong on purpose: a block may not end on the last element, so the bound is off by one.
    n = len(nums)
    ends = [0] * (n + 1)
    cur = 0
    for i in range(n):
        cur -= ends[i]
        need = nums[i] - cur
        if need < 0:
            return False
        if need > 0:
            if i + k >= n:
                return False
            cur += need
            ends[i + k] += need
    return True
