def maximize_sum(nums: list[int], k: int) -> int:
    largest = max(nums)
    # Each round picks the current largest, which is the value put back the round before.
    return largest * k + k * (k - 1) // 2
