def longest_shared_digits(nums: list[int]) -> int:
    digit_sets = [set(str(x)) for x in nums]
    n = len(nums)
    best = [1] * n
    for i in range(n):
        for j in range(i):
            if best[j] + 1 > best[i] and digit_sets[i] & digit_sets[j]:
                best[i] = best[j] + 1
    return max(best)
