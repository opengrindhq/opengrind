def sort_rotated(nums: list[int]) -> list[int]:
    n = len(nums)
    for start in range(n):
        out = nums[start:] + nums[:start]
        drop = 0
        for i in range(1, n):
            before = out[i - 1]
            value = out[i]
            if value < before:
                drop = i
                break
        if drop == 0:
            return out
    return nums[:]
