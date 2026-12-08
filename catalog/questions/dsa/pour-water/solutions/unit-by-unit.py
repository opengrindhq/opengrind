def pour_water(heights: list[int], volume: int, k: int) -> list[int]:
    level = list(heights)
    n = len(level)
    for _ in range(volume):
        left = i = k
        while i > 0 and level[i - 1] <= level[i]:
            i -= 1
            if level[i] < level[left]:
                left = i
        right = j = k
        while j < n - 1 and level[j + 1] <= level[j]:
            j += 1
            if level[j] < level[right]:
                right = j
        if level[left] < level[k]:
            spot = left
        elif level[right] < level[k]:
            spot = right
        else:
            spot = k
        level[spot] += 1
    return level
