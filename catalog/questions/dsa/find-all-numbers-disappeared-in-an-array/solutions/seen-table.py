def find_disappeared_numbers(nums: list[int]) -> list[int]:
    n = len(nums)
    seen = [False] * (n + 1)
    for x in nums:
        seen[x] = True
    missing = []
    for v in range(1, n + 1):
        if not seen[v]:
            missing.append(v)
    return missing
