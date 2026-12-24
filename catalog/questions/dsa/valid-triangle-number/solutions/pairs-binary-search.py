import bisect


def triangle_number(nums: list[int]) -> int:
    sides = sorted(nums)
    n = len(sides)
    count = 0
    for j in range(n):
        for i in range(j):
            total = sides[i] + sides[j]
            # The first position whose length is too long. Those after j and before it close a triangle.
            end = bisect.bisect_left(sides, total)
            found = max(0, end - (j + 1))
            count += found
    return count
