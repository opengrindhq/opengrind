def get_averages(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    size = 2 * k + 1
    avgs = [-1] * n
    if size > n:
        return avgs
    # The first full window, centred at k, is the only one added up value by value.
    window = 0
    for j in range(size):
        window += nums[j]
    avgs[k] = window // size
    for centre in range(k + 1, n - k):
        entering = nums[centre + k]
        leaving = nums[centre - k - 1]
        window += entering - leaving
        avgs[centre] = window // size
    return avgs
