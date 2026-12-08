def find_error_nums(nums: list[int]) -> list[int]:
    # Wrong on purpose: the loop stops one short, so the largest value is never checked.
    n = len(nums)
    seen = [0] * (n + 1)
    for x in nums:
        seen[x] += 1
    dup = missing = 0
    for v in range(1, n):
        if seen[v] == 2:
            dup = v
        elif seen[v] == 0:
            missing = v
    return [dup, missing]
