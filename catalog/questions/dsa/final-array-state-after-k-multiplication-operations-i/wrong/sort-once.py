def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong: looks for the smallest number once and multiplies that same index every time
    res = list(nums)
    min_idx = 0
    for i in range(1, len(res)):
        if res[i] < res[min_idx]:
            min_idx = i
    for op in range(k):
        res[min_idx] *= multiplier
    return res
