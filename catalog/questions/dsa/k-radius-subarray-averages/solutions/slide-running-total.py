def get_averages(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    size = 2 * k + 1
    avgs = [-1] * n
    if size > n:
        return avgs
    # The total of the window centred at k, then one step per centre: add the value entering on the
    # right, remove the value leaving on the left.
    window = sum(nums[:size])
    avgs[k] = window // size
    for centre in range(k + 1, n - k):
        window += nums[centre + k] - nums[centre - k - 1]
        avgs[centre] = window // size
    return avgs
