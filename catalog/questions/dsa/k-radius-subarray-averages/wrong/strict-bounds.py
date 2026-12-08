def get_averages(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: a window must lie strictly inside the list, so the first and last full windows are lost.
    n = len(nums)
    size = 2 * k + 1
    avgs = [-1] * n
    if size > n:
        return avgs
    window = sum(nums[:size])
    for centre in range(k, n - k):
        if centre - k > 0 and centre + k < n - 1:
            avgs[centre] = window // size
        window += nums[centre + k + 1] - nums[centre - k] if centre + k + 1 < n else 0
    return avgs
