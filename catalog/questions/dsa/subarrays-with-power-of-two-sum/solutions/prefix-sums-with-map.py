def power_of_two_subarrays(nums: list[int]) -> list[list[int]]:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    total = prefix[-1]
    powers = []
    p = 1
    while p <= total:
        powers.append(p)
        p *= 2
    seen = {0: [0]}
    result = []
    for j in range(1, len(prefix)):
        s = prefix[j]
        for p in powers:
            if p > s:
                break
            for i in seen.get(s - p, []):
                result.append([i, j - 1])
        seen.setdefault(s, []).append(j)
    result.sort()
    return result
