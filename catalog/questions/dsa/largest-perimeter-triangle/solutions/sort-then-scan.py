def largest_perimeter(nums: list[int]) -> int:
    sides = sorted(nums)
    for i in range(len(sides) - 1, 1, -1):
        longest = sides[i]
        # The two sides just below are the longest partners this one can have.
        shortest, mid = sides[i - 2], sides[i - 1]
        total = shortest + mid
        if total > longest:
            return total + longest
    return 0
