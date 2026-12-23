import bisect


def median_sliding_window(nums: list[int], k: int) -> list[float]:
    window = sorted(nums[:k])
    out = []
    mid = k // 2
    for start in range(len(nums) - k + 1):
        end = start + k - 1  # the window is start..end
        if start > 0:
            # The window moved one place: take out the number that left, put in the one that entered.
            gone = nums[start - 1]
            drop = bisect.bisect_left(window, gone)
            window.pop(drop)
            add = bisect.bisect_left(window, nums[end])
            window.insert(add, nums[end])
        if k % 2:
            median = float(window[mid])
        else:
            other = mid - 1  # an even window has two middles
            median = (window[other] + window[mid]) / 2
        out.append(median)
    return out
