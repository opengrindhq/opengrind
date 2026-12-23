def first_missing_positive(nums: list[int]) -> int:
    n = len(nums)
    # One of 1 to n + 1 is always missing, so this loop always returns.
    for answer in range(1, n + 2):
        at = 0
        while at < n and nums[at] != answer:
            at += 1
        if at == n:
            return answer
