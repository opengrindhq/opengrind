def median_sliding_window(nums: list[int], k: int) -> list[float]:
    # Wrong on purpose: an even window returns its upper middle value instead of the mean of the two.
    out = []
    for i in range(len(nums) - k + 1):
        window = sorted(nums[i:i + k])
        out.append(float(window[k // 2]))
    return out
