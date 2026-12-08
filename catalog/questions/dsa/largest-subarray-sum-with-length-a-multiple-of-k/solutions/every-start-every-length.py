def max_subarray_sum(nums: list[int], k: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = None
    for start in range(len(nums)):
        for end in range(start + k, len(nums) + 1, k):
            total = prefix[end] - prefix[start]
            if best is None or total > best:
                best = total
    return best
