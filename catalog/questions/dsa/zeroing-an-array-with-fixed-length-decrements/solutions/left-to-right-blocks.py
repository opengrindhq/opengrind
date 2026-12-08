def check_array(nums: list[int], k: int) -> bool:
    n = len(nums)
    # ends[i]: how much lowering stops covering position i (blocks that started k positions earlier).
    ends = [0] * (n + 1)
    cur = 0
    for i in range(n):
        cur -= ends[i]
        need = nums[i] - cur
        if need < 0:
            return False
        if need > 0:
            if i + k > n:
                return False
            cur += need
            ends[i + k] += need
    return True
