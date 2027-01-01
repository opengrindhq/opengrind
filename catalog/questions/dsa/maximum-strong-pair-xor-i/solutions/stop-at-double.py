def maximum_strong_pair_xor(nums: list[int]) -> int:
    ordered = sorted(nums)
    best = 0
    for i in range(len(ordered) - 1):
        x = ordered[i]
        limit = 2 * x
        for j in range(i + 1, len(ordered)):
            y = ordered[j]
            if y > limit:
                break
            value = x ^ y
            best = max(best, value)
    return best
