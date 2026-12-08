def get_averages(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    avgs = [-1] * n
    # Only centres with k values on each side have an average; the rest stay -1.
    for centre in range(k, n - k):
        window = nums[centre - k: centre + k + 1]
        avgs[centre] = sum(window) // (2 * k + 1)
    return avgs
