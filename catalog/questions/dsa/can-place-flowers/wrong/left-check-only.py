def can_place_flowers(flowerbed: list[int], n: int) -> bool:
    # Wrong on purpose: only looks at the plot before, never at the one after.
    planted = 0
    prev_taken = False
    for spot in flowerbed:
        if spot == 0 and not prev_taken:
            planted += 1
            prev_taken = True
        else:
            prev_taken = spot == 1
    return planted >= n
