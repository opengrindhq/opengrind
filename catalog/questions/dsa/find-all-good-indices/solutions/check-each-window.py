def good_indices(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    out = []
    for i in range(k, n - k):
        before = nums[i - k:i]
        after = nums[i + 1:i + k + 1]
        if all(a >= b for a, b in zip(before, before[1:])) and all(a <= b for a, b in zip(after, after[1:])):
            out.append(i)
    return out
