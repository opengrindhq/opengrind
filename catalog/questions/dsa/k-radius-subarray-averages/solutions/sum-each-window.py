def get_averages(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    size = 2 * k + 1
    avgs = [-1] * n
    # Only centres with k values on each side have an average; the rest stay -1.
    for centre in range(k, n - k):
        window = 0
        for j in range(centre - k, centre + k + 1):  # every value of this window, from scratch
            window += nums[j]
        avgs[centre] = window // size
    return avgs
