def can_place_flowers(flowerbed: list[int], n: int) -> bool:
    planted = 0
    prev_taken = False
    for i, spot in enumerate(flowerbed):
        next_taken = i + 1 < len(flowerbed) and flowerbed[i + 1] == 1
        if spot == 0 and not prev_taken and not next_taken:
            planted += 1
            prev_taken = True
        else:
            prev_taken = spot == 1
    return planted >= n
