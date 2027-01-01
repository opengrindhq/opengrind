def good_indices(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    out = []
    for i in range(k, n - k):
        # The k values before i: no value may be higher than the one before it.
        left_ok = True
        for p in range(i - k + 1, i):
            if nums[p - 1] < nums[p]:
                left_ok = False
                break
        # The k values after i: no value may be lower than the one before it.
        right_ok = True
        for q in range(i + 2, i + k + 1):
            if nums[q - 1] > nums[q]:
                right_ok = False
                break
        if left_ok and right_ok:
            out.append(i)
    return out
