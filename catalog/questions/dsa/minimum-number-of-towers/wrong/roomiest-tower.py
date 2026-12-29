def min_towers(arr: list[int]) -> int:
    # Wrong on purpose: each cube goes on the largest top that can hold it.
    towers: list[list[int]] = []
    for cube in arr:
        best = -1
        for i in range(len(towers)):
            top = towers[i][-1]
            if top > cube and (best == -1 or top > towers[best][-1]):
                best = i
        if best == -1:
            best = len(towers)
            towers.append([])
        towers[best].append(cube)
    return len(towers)
