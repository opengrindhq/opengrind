def three_sum(nums: list[int]) -> list[list[int]]:
    found = set()
    n = len(nums)
    for i in range(n - 2):
        for j in range(i + 1, n - 1):
            for k in range(j + 1, n):
                total = nums[i] + nums[j] + nums[k]
                if total == 0:
                    triple = tuple(sorted((nums[i], nums[j], nums[k])))
                    found.add(triple)  # sorted, so the same three values are kept once
    return [list(triple) for triple in sorted(found)]
