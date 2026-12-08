def max_subarray_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: behaves as if no value may repeat, whatever k is.
    last_seen: dict[int, int] = {}
    left = 0
    best = 0
    for right, value in enumerate(nums):
        if value in last_seen and last_seen[value] >= left:
            left = last_seen[value] + 1
        last_seen[value] = right
        best = max(best, right - left + 1)
    return best
