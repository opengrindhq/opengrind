def longest_shared_digits(nums: list[int]) -> int:
    digit_sets = [set(str(x)) for x in nums]
    n = len(nums)
    # best[i]: the longest chain that ends at nums[i]. Alone, a number is a chain of 1.
    best = [1] * n
    for i in range(n):
        for j in range(i):
            shared = digit_sets[i] & digit_sets[j]
            if shared and best[j] + 1 > best[i]:
                best[i] = best[j] + 1
    return max(best)
