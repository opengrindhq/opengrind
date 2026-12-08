def pour_water(heights: list[int], volume: int, k: int) -> list[int]:
    level = list(heights)
    n = len(level)
    for _ in range(volume):
        spot = k
        if k > 0 and level[k - 1] < level[k]:
            spot = k - 1
        elif k < n - 1 and level[k + 1] < level[k]:
            spot = k + 1
        level[spot] += 1
    return level
