def median_sliding_window(nums: list[int], k: int) -> list[float]:
    out = []
    mid = k // 2
    for start in range(len(nums) - k + 1):
        end = start + k - 1  # the window is start..end
        window = sorted(nums[start:end + 1])
        if k % 2:
            median = float(window[mid])
        else:
            other = mid - 1  # an even window has two middles
            median = (window[other] + window[mid]) / 2
        out.append(median)
    return out
