def median_sliding_window(nums: list[int], k: int) -> list[float]:
    # Wrong on purpose: an even window returns its upper middle value instead of the mean of the two.
    out = []
    mid = k // 2
    other = mid - 1  # the middle an even window also has, and this version never reads
    for start in range(len(nums) - k + 1):
        end = start + k - 1
        window = sorted(nums[start:end + 1])
        median = float(window[mid])
        out.append(median)
    return out
