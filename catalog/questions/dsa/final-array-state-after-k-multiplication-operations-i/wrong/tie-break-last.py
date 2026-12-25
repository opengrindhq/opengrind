def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong: an equal number takes over, so a tie picks the last index
    res = list(nums)
    for op in range(k):
        min_idx = 0
        for i in range(1, len(res)):
            if res[i] <= res[min_idx]:
                min_idx = i
        res[min_idx] *= multiplier
    return res
