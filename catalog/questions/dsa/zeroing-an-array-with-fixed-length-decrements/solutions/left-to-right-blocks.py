def check_array(nums: list[int], k: int) -> bool:
    n = len(nums)
    # ends[i]: how many blocks stop just before position i (they started k positions earlier).
    ends = [0] * (n + 1)
    cur = 0
    for i in range(n):
        covering = cur - ends[i]
        need = nums[i] - covering
        if need < 0:
            return False
        if need > 0:
            if i + k > n:
                return False
            ends[i + k] += need
        cur = covering + need
    return True
