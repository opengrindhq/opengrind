def min_towers(arr: list[int]) -> int:
    # Every tower is kept whole, from its floor cube up to its top.
    towers: list[list[int]] = []
    for cube in arr:
        # best is the tower with the smallest top that is still larger than the cube.
        best = -1
        for i in range(len(towers)):
            top = towers[i][-1]
            if top > cube and (best == -1 or top < towers[best][-1]):
                best = i
        if best == -1:
            # No top is larger, so the cube starts a new tower.
            best = len(towers)
            towers.append([])
        towers[best].append(cube)
    return len(towers)
