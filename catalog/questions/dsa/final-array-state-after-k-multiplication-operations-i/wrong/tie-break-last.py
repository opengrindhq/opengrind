def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong: breaks ties by selecting the last occurrence of the minimum value
    res = list(nums)
    for _ in range(k):
        min_idx = 0
        for i in range(1, len(res)):
            if res[i] <= res[min_idx]:
                min_idx = i
        res[min_idx] *= multiplier
    return res
