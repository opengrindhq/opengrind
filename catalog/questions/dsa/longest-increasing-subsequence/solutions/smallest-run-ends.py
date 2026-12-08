from bisect import bisect_left


def length_of_lis(nums: list[int]) -> int:
    # ends[k] is the smallest value that can end a rising run of length k + 1.
    ends: list[int] = []
    for x in nums:
        i = bisect_left(ends, x)
        if i == len(ends):
            ends.append(x)
        else:
            ends[i] = x
    return len(ends)
