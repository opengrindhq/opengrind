def most_competitive(nums: list[int], k: int) -> list[int]:
    out: list[int] = []
    last = -1
    n = len(nums)
    for slot in range(k):
        # The pick for this slot must leave k - slot - 1 values after it.
        stop = n - (k - slot - 1)
        best = last + 1
        for i in range(last + 1, stop):
            if nums[i] < nums[best]:
                best = i
        out.append(nums[best])
        last = best
    return out
