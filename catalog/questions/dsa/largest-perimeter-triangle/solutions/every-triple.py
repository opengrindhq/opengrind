def largest_perimeter(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                shortest, mid, longest = sorted((nums[i], nums[j], nums[k]))
                total = shortest + mid
                if total > longest:
                    perimeter = total + longest
                    best = max(best, perimeter)
    return best
