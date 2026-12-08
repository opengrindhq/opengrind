def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong: assumes the same element stays the minimum for all operations
    res = list(nums)
    min_idx = 0
    for i in range(1, len(res)):
        if res[i] < res[min_idx]:
            min_idx = i
    for _ in range(k):
        res[min_idx] *= multiplier
    return res
