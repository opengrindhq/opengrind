import bisect


def median_sliding_window(nums: list[int], k: int) -> list[float]:
    window = sorted(nums[:k])
    out = []
    for i in range(len(nums) - k + 1):
        if i:
            # Move the window one place: take out the number that left, put in the one that entered.
            window.pop(bisect.bisect_left(window, nums[i - 1]))
            bisect.insort(window, nums[i + k - 1])
        if k % 2:
            out.append(float(window[k // 2]))
        else:
            out.append((window[k // 2 - 1] + window[k // 2]) / 2)
    return out
