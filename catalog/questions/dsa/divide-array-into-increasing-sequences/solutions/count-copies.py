def divide_into_increasing(nums: list[int], k: int) -> str:
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    most = max(counts.values())
    return "YES" if most * k <= len(nums) else "NO"
