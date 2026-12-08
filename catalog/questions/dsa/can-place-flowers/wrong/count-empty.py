def can_place_flowers(flowerbed: list[int], n: int) -> bool:
    # Wrong on purpose: assumes every empty plot can take a flower.
    empty = flowerbed.count(0)
    return n == 0 or empty >= 2 * n - 1
