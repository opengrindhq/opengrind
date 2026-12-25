def find_subsequences(nums: list[int]) -> list[list[int]]:
    n = len(nums)
    found = set()
    for mask in range(1 << n):
        # One bit for each position: 1 takes the entry there, 0 leaves it.
        bits = [mask >> i & 1 for i in range(n)]
        picked = tuple(nums[i] for i in range(n) if bits[i])
        if len(picked) >= 2 and all(a <= b for a, b in zip(picked, picked[1:])):
            found.add(picked)
    return [list(p) for p in found]
