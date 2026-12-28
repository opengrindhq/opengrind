def check_array(nums: list[int], k: int) -> bool:
    # Wrong on purpose: an element with no room for a block is skipped, though it is still above zero.
    n = len(nums)
    ends = [0] * (n + 1)
    cur = 0
    for i in range(n):
        cur -= ends[i]
        need = nums[i] - cur
        if need < 0:
            return False
        if need > 0 and i + k <= n:
            cur += need
            ends[i + k] += need
    return True
