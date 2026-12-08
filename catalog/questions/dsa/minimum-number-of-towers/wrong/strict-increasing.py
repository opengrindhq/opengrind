from bisect import bisect_left


def min_towers(arr: list[int]) -> int:
    # Wrong on purpose: equal cubes are treated as if they could share a tower.
    tops = []
    for cube in arr:
        i = bisect_left(tops, cube)
        if i == len(tops):
            tops.append(cube)
        else:
            tops[i] = cube
    return len(tops)
