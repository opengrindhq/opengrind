import bisect


def triangle_number(nums: list[int]) -> int:
    s = sorted(nums)
    n = len(s)
    count = 0
    for j in range(n):
        for i in range(j):
            # Positions after j with a length below the sum of s[i] and s[j] close a triangle with both.
            end = bisect.bisect_left(s, s[i] + s[j])
            count += max(0, end - (j + 1))
    return count
