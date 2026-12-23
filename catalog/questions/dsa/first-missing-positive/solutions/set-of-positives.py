def first_missing_positive(nums: list[int]) -> int:
    n = len(nums)
    seen = {x for x in nums if x > 0}
    # One of 1 to n + 1 is always missing, so this loop always returns.
    for answer in range(1, n + 2):
        found = answer in seen
        if not found:
            return answer
