def four_sum(nums: list[int], target: int) -> list[list[int]]:
    found = set()
    n = len(nums)
    for i in range(n - 3):
        for j in range(i + 1, n - 2):
            for k in range(j + 1, n - 1):
                for m in range(k + 1, n):
                    total = nums[i] + nums[j] + nums[k] + nums[m]
                    if total == target:
                        group = tuple(sorted((nums[i], nums[j], nums[k], nums[m])))
                        found.add(group)  # sorted, so the same four values are kept once
    return [list(group) for group in found]
