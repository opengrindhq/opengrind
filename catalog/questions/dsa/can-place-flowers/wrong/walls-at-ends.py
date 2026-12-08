def can_place_flowers(flowerbed: list[int], n: int) -> bool:
    # Wrong on purpose: treats the ground past each end as if a flower stood there.
    planted = 0
    prev_taken = True
    for i, spot in enumerate(flowerbed):
        next_taken = i == len(flowerbed) - 1 or flowerbed[i + 1] == 1
        if spot == 0 and not prev_taken and not next_taken:
            planted += 1
            prev_taken = True
        else:
            prev_taken = spot == 1
    return planted >= n
