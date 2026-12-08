def find_subsequences(nums: list[int]) -> list[list[int]]:
    n = len(nums)
    found = set()
    for mask in range(1 << n):
        picked = tuple(nums[i] for i in range(n) if mask >> i & 1)
        if len(picked) >= 2 and all(a <= b for a, b in zip(picked, picked[1:])):
            found.add(picked)
    return [list(p) for p in found]
