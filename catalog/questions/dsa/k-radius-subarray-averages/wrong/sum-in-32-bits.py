def wrap32(x: int) -> int:
    # Wrong on purpose: behaves like a signed 32-bit integer.
    return ((x + 2**31) % 2**32) - 2**31


def get_averages(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    size = 2 * k + 1
    avgs = [-1] * n
    if size > n:
        return avgs
    window = 0
    for j in range(size):
        window = wrap32(window + nums[j])
    avgs[k] = window // size
    for centre in range(k + 1, n - k):
        window = wrap32(window + nums[centre + k] - nums[centre - k - 1])
        avgs[centre] = window // size
    return avgs
