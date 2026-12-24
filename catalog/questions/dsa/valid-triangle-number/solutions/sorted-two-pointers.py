def triangle_number(nums: list[int]) -> int:
    sides = sorted(nums)
    count = 0
    for k in range(len(sides) - 1, 1, -1):
        longest = sides[k]
        i, j = 0, k - 1
        while i < j:
            shortest, mid = sides[i], sides[j]
            total = shortest + mid
            if total > longest:
                # Every position from i up to j - 1 also reaches past the longest side together with j.
                found = j - i
                count += found
                j -= 1
            else:
                i += 1
    return count
