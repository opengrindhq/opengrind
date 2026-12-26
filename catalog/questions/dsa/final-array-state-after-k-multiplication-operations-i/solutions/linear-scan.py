def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    res = list(nums)
    for op in range(k):
        min_idx = 0
        for i in range(1, len(res)):
            if res[i] < res[min_idx]:  # strictly smaller, so a tie keeps the earlier index
                min_idx = i
        res[min_idx] *= multiplier
    return res
