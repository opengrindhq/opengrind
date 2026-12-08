from bisect import bisect_right


def min_towers(arr: list[int]) -> int:
    tops = []
    for cube in arr:
        i = bisect_right(tops, cube)
        if i == len(tops):
            tops.append(cube)
        else:
            tops[i] = cube
    return len(tops)
